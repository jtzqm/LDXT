using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Dtos;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.SqlRepository
{
    public class WorkspaceDbContext : DbContext
    {
        /// <summary>
        /// 由启动时从配置（ConnectionStrings:Default）注入的连接串。
        /// </summary>
        public static string? ConfiguredConnectionString { get; set; }

        /// <summary>
        /// 连接串优先级：环境变量 WEN_DB_CONNECTION > 配置注入。
        /// 未配置时直接失败，避免退回硬编码凭据。
        /// </summary>
        private static string ResolveConnectionString()
        {
            string? fromEnvironment = Environment.GetEnvironmentVariable("WEN_DB_CONNECTION");
            if (!string.IsNullOrWhiteSpace(fromEnvironment))
            {
                return fromEnvironment;
            }

            if (!string.IsNullOrWhiteSpace(ConfiguredConnectionString))
            {
                return ConfiguredConnectionString!;
            }

            throw new InvalidOperationException(
                "未配置数据库连接串。请设置环境变量 WEN_DB_CONNECTION，或在 appsettings 中配置 ConnectionStrings:Default。");
        }

        public WorkspaceDbContext()
        {
        }

        public WorkspaceDbContext(DbContextOptions<WorkspaceDbContext> options) : base(options)
        {
        }
#if DEBUG
        public static readonly ILoggerFactory MyLoggerFactory = LoggerFactory.Create(builder => builder.AddDebug()
// .AddConsole()
);
#endif

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql(ResolveConnectionString());
            }
#if DEBUG
            optionsBuilder.UseLoggerFactory(MyLoggerFactory);
#endif

        }

        /// <summary>
        /// PostgreSQL 会把未加引号的标识符转为小写，而建库脚本创建的表/列均为小写。
        /// 这里统一把实体映射的表名、列名、schema 转为小写，避免 Npgsql 生成带引号的
        /// 混合大小写标识符（如 "Tb_sys_User"."Id"）导致 42P01/42703 错误。
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var tableName = entityType.GetTableName();
                if (!string.IsNullOrEmpty(tableName))
                {
                    entityType.SetTableName(tableName.ToLowerInvariant());
                }
                var schema = entityType.GetSchema();
                if (!string.IsNullOrEmpty(schema))
                {
                    entityType.SetSchema(schema.ToLowerInvariant());
                }
                foreach (var property in entityType.GetProperties())
                {
                    var columnName = property.GetColumnName();
                    if (!string.IsNullOrEmpty(columnName))
                    {
                        property.SetColumnName(columnName.ToLowerInvariant());
                    }
                }
            }
            base.OnModelCreating(modelBuilder);
        }

        // =====================================================================
        //  DateTime 统一规范化（写库前）
        //  Npgsql 10 写 timestamptz 参数时只接受 Kind=Utc，而业务代码大量使用
        //  DateTime.Now（Kind=Local）甚至反序列化出来的 Kind=Unspecified，
        //  直接保存会抛：
        //    Cannot write DateTime with Kind=Local/Unspecified to PostgreSQL type
        //    'timestamp with time zone', only UTC is supported
        //  这里在 SaveChanges 前把所有待写入的 DateTime 统一转成 UTC：
        //    - Utc         原样
        //    - Local       转 UTC
        //    - Unspecified 视为服务器本地时间（与 UtcTime.cs 的查询口径一致）再转 UTC
        //  一处兜底，覆盖全部仓储/服务的写路径。
        // =====================================================================
        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            NormalizeDateTimesToUtc();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            NormalizeDateTimesToUtc();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        private void NormalizeDateTimesToUtc()
        {
            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.State != EntityState.Added && entry.State != EntityState.Modified)
                {
                    continue;
                }

                foreach (var prop in entry.Properties)
                {
                    var clrType = prop.Metadata.ClrType;
                    if (clrType != typeof(DateTime) && clrType != typeof(DateTime?))
                    {
                        continue;
                    }

                    if (prop.CurrentValue is DateTime value)
                    {
                        prop.CurrentValue = ToUtc(value);
                    }
                }
            }
        }

        private static DateTime ToUtc(DateTime value)
        {
            return value.Kind switch
            {
                DateTimeKind.Utc => value,
                DateTimeKind.Local => value.ToUniversalTime(),
                _ => DateTime.SpecifyKind(value, DateTimeKind.Local).ToUniversalTime()
            };
        }

        public DbSet<UserEntity> Users { get; set; }
        public DbSet<OperLogEntity> OperLogs { get; set; }
        public DbSet<RoleEntity> Roles { get; set; }
        public DbSet<MenuEntity> Menus { get; set; }
        public DbSet<RoleMenuEntity> RoleMenus { get; set; }


        public DbSet<UserDetailEntity> UserDetails { get; set; }
        public DbSet<DepartmentEntity> Departments { get; set; }
        public DbSet<CustomerEntity> Customers { get; set; }
        public DbSet<OrderEntity> Orders { get; set; }
        public DbSet<OrderDetailEntity> OrderDetails { get; set; }
        public DbSet<UserOrderEntity> UserOrders { get; set; }
        public DbSet<OrderReportEntity> OrderReports { get; set; }
        public DbSet<FilesEntity> Files { get; set; }

        public DbSet<OrderReportApproveEntity> OrderReportApproves { get; set; }

        public DbSet<PartnerEntity> Partners { get; set; }

        public DbSet<InOutTypeEntity> InOutTypes { get; set; }
        public DbSet<IncomeEntity> Incomes { get; set; }
       public DbSet<ExpensesEntity> Expenses { get; set; }

        public DbSet<CompanyEntity> Companies { get; set; }

        // public DbSet<OrderReportApproveV2Entity> OrderReportApproveV2s { get; set; }

        //   public  DbSet<OrderReportHistoryEntity> OrderReportHistorys { get; set; }

        //视图
        public DbSet<DepartmentDto> DepartmentViwes { get; set; }
        public DbSet<OrderDto> OrderViews { get; set; }
        public DbSet<UserOrderDto> UserOrderViews { get; set; }
        public DbSet<OrderReportApproveDto> OrderReportApproveViews { get; set; }

        public DbSet<OrderDetailView> OrderDetailViews { get; set; }

        public DbSet<PersonalPerformanceView> OrderReportViews { get; set; }


        public DbSet<PartnerDto> PartnersView { get; set; }

        public DbSet<CustomerDto> CustomersView { get; set; }


        public DbSet<IncomeView> IncomeViews { get; set; }  
        public DbSet<ExpensesView> ExpensesViews { get; set; }
    }
}