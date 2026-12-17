using Autofac;
using Autofac.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Net;
using System.Text;
using WorkspaceManagement.Api.Tools;
using WorkspaceManagement.Api.WorkspaceFilter;
using WorkspaceManagement.Models;
using WorkspaceManagement.Service.Interfaces.System;
using WorkspaceManagement.SqlRepository;

namespace WorkspaceManagement.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ===== 安全配置：连接串与 JWT 密钥一律来自配置/环境变量，不再硬编码 =====
            WorkspaceDbContext.ConfiguredConnectionString = builder.Configuration.GetConnectionString("Default");

            // 环境变量优先，便于容器/服务器侧注入，避免密钥落到配置文件
            string? jwtSecretKey = Environment.GetEnvironmentVariable("WEN_JWT_SECRET")
                                   ?? builder.Configuration["Jwt:SecretKey"];
            JwtSecurityConst.Configure(jwtSecretKey,
                                       builder.Configuration["Jwt:Issuer"],
                                       builder.Configuration["Jwt:Audience"]);

            string[] allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                                      ?? Array.Empty<string>();

            builder.Services.AddControllers(ops =>
            {
                //添加过滤器
                ops.Filters.Add<ApiExceptionFilterAttribute>();
            }).AddNewtonsoftJson(options =>
            {   // 设置时间格式
                options.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
            });
            builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddHttpContextAccessor();
            // DbContext 按请求作用域注册，仓储通过构造注入共享同一实例，避免每次操作 new DbContext()
            builder.Services.AddDbContext<WorkspaceDbContext>(ServiceLifetime.Scoped);

            // 定时备份后台服务（仅在 WEN_BACKUP_AUTO=true 时真正工作）
            builder.Services.AddHostedService<WorkspaceManagement.Service.Implementations.System.BackupScheduler>();

            builder.Services.AddSwaggerGen(c =>
            {
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = @"JWT Authorization header using the Bearer scheme.
                      Enter 'Bearer' [space] and then your token in the text input below.
                      Example: 'Bearer 12345abcdef'",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });
            });

            #region Cors
            var MyAllowSpecificOrigins = "wen.workspace";
            builder.Services.AddCors(options =>
            {
                options.AddPolicy(name: MyAllowSpecificOrigins,
                                  policy =>
                                  {
                                      if (allowedOrigins.Length > 0)
                                      {
                                          // 仅允许配置中显式列出的来源携带凭据访问
                                          policy.WithOrigins(allowedOrigins)
                                                .AllowAnyHeader()
                                                .AllowAnyMethod()
                                                .AllowCredentials();
                                      }
                                      else
                                      {
                                          // 未配置来源时不允许任何跨域请求；同域部署（Nginx 反代）无需跨域
                                          policy.WithOrigins(Array.Empty<string>())
                                                .AllowAnyHeader()
                                                .AllowAnyMethod();
                                      }
                                  });
            });
            #endregion

            // 反向代理（Nginx）场景：信任本机代理转发的 X-Forwarded-For / X-Forwarded-Proto，
            // 否则 HttpContext.Connection.RemoteIpAddress 永远是 127.0.0.1：
            //   - 登录节流 key 退化成全局共享，任何人输错 5 次即可锁死 admin
            //   - 审计日志里所有来源 IP 都记成 127.0.0.1
            // 默认只信任回环地址上的代理，外部伪造的 X-Forwarded-For 会被忽略。
            builder.Services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            });

            // 监听地址：生产环境默认只监听本机回环（由 Nginx 反代），
            // 需要直接对外时用 WEN_BIND_HOST=0.0.0.0 显式打开。
            string? bindHost = Environment.GetEnvironmentVariable("WEN_BIND_HOST");
            if (string.IsNullOrWhiteSpace(bindHost))
            {
                bindHost = builder.Environment.IsProduction() ? "127.0.0.1" : "0.0.0.0";
            }
            string httpPort = Environment.GetEnvironmentVariable("WEN_HTTP_PORT") ?? "9091";
            builder.WebHost.ConfigureKestrel(ops =>
            {
                ops.Limits.MaxRequestBodySize = 1024 * 1024 * 50;
                if (!int.TryParse(httpPort, out int port)) port = 9091;
                if (bindHost == "*" || bindHost == "0.0.0.0" || bindHost == "::" || !IPAddress.TryParse(bindHost, out var ip))
                {
                    ops.ListenAnyIP(port);
                }
                else
                {
                    ops.Listen(ip, port);
                }
            });

            #region 身份认证
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {
                options.EventsType = typeof(JwtBearerEventsExtend);
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = JwtSecurityConst.JwtIssuer,
                    ValidAudience = JwtSecurityConst.JwtAudience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtSecurityConst.JwtSecretKey))
                };
            });
            #endregion

            builder.Host.ConfigureContainer<ContainerBuilder>(cb => cb.RegisterModule(new WorkspaceRegisterModule()));
            var app = builder.Build();

            // 必须在最前面：让后续中间件/控制器拿到的 RemoteIpAddress、Scheme 是真实客户端信息
            app.UseForwardedHeaders();

            // 生产环境不暴露 Swagger，避免接口清单与调试入口对外可见
            if (!app.Environment.IsProduction())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // 统一安全响应头
            app.Use(async (context, next) =>
            {
                var headers = context.Response.Headers;
                headers["X-Content-Type-Options"] = "nosniff";
                headers["X-Frame-Options"] = "DENY";
                headers["Referrer-Policy"] = "no-referrer";
                headers["X-Permitted-Cross-Domain-Policies"] = "none";
                await next.Invoke();
            });

            if (!Directory.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "uploadFiles")))
            {
                Directory.CreateDirectory(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "uploadFiles"));
            }

            app.UseCors(MyAllowSpecificOrigins);

            app.UseAuthentication();

            // ---- 附件访问鉴权 ----
            // 附件可能是合同/发票等敏感文件，不再允许匿名按 URL 直接下载。
            // 浏览器直接打开附件时无法带 Authorization 头，因此允许 ?access_token=<jwt>（见 JwtBearerEventsExtend.MessageReceived）。
            app.Use(async (context, next) =>
            {
                if (context.Request.Path.StartsWithSegments("/uploadFiles"))
                {
                    if (context.User?.Identity?.IsAuthenticated != true)
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        await context.Response.WriteAsJsonAsync(new ApiResult { Code = 401, Messages = "请先登录" });
                        return;
                    }
                }
                await next.Invoke();
            });

            app.UseStaticFiles(new StaticFileOptions()
            {
                FileProvider = new PhysicalFileProvider(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "uploadFiles")),
                RequestPath = "/uploadFiles",
                OnPrepareResponse = ctx =>
                {
                    // 附件一律禁止内容嗅探；非图片强制下载，避免被浏览器当作页面渲染
                    ctx.Context.Response.Headers["X-Content-Type-Options"] = "nosniff";
                    string extension = Path.GetExtension(ctx.File.Name).ToLowerInvariant();
                    bool isImage = extension == ".jpg" || extension == ".jpeg" || extension == ".png"
                                   || extension == ".gif" || extension == ".bmp";
                    if (!isImage)
                    {
                        ctx.Context.Response.Headers["Content-Disposition"] = "attachment";
                    }
                }
            });

            // ---- 用户状态与令牌吊销校验 ----
            // 1) 令牌版本（tv 声明）与库中 TokenVersion 不一致 → 立即失效（登出/改密/角色权限变更后旧令牌不可再用）
            // 2) 账户被锁定 → 禁止一切写操作
            // 注意：必须从 context.RequestServices（请求作用域）解析，不能从 app.Services（根容器）解析，
            //       否则 Scoped 的 DbContext 会被提升为全局共享，并发请求下会互相踩踏。
            app.Use(async (context, next) =>
            {
                if (context.User?.Identity?.IsAuthenticated == true)
                {
                    var userIdClaim = context.User.FindFirst("userId")?.Value;
                    if (!Guid.TryParse(userIdClaim, out var userId))
                    {
                        await WriteApiResult(context, 401, "登录已失效，请重新登录");
                        return;
                    }

                    var userService = context.RequestServices.GetRequiredService<IUserService>();
                    var user = userService.GetById(userId);
                    if (user == null || user.Deleted)
                    {
                        await WriteApiResult(context, 401, "登录已失效，请重新登录");
                        return;
                    }

                    var tvClaim = context.User.FindFirst("tv")?.Value;
                    if (!int.TryParse(tvClaim, out int tokenVersion) || tokenVersion != user.TokenVersion)
                    {
                        await WriteApiResult(context, 401, "登录已失效，请重新登录");
                        return;
                    }

                    bool isWrite = !HttpMethods.IsGet(context.Request.Method)
                                   && !HttpMethods.IsHead(context.Request.Method)
                                   && !HttpMethods.IsOptions(context.Request.Method);
                    if (isWrite && user.Locked == true)
                    {
                        await WriteApiResult(context, 503, "账户已被锁定，无法更改数据，请联系管理员！");
                        return;
                    }
                }
                await next.Invoke();
            });

            app.UseAuthorization();

            // 操作审计（只记录写操作元数据）
            app.UseMiddleware<OperLogMiddleware>();

            app.MapControllers();

            // 健康检查：匿名访问，供 systemd / 负载均衡 / 监控探活，不依赖业务账号
            app.MapGet("/api/health", async (WorkspaceDbContext db) =>
            {
                bool dbOk;
                try
                {
                    dbOk = await db.Database.CanConnectAsync();
                }
                catch
                {
                    dbOk = false;
                }

                return Results.Json(new
                {
                    status = dbOk ? "ok" : "degraded",
                    database = dbOk ? "ok" : "down",
                    time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    version = typeof(Program).Assembly.GetName().Version?.ToString() ?? "1.0.0"
                }, statusCode: dbOk ? StatusCodes.Status200OK : StatusCodes.Status503ServiceUnavailable);
            });

            app.Run();
        }

        private static async Task WriteApiResult(HttpContext context, int code, string message)
        {
            context.Response.StatusCode = StatusCodes.Status200OK;
            await context.Response.WriteAsJsonAsync(new ApiResult { Code = code, Messages = message });
        }
    }
}
