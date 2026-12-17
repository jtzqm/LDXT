using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Api.Tools
{
    public  class JwtManage
    {
        public static string CreateToken(List<Claim> userclaims)
        {

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtSecurityConst.JwtSecretKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = userclaims;
            var token = new JwtSecurityToken(
               JwtSecurityConst.JwtIssuer,
              JwtSecurityConst.JwtAudience,
                claims,
                expires: DateTime.Now.AddMinutes(60*2 ),
                signingCredentials: credentials
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    /// <summary>
    /// JWT 参数。密钥不再硬编码，启动时由配置/环境变量注入。
    /// </summary>
    internal static class JwtSecurityConst
    {
        private static string _secretKey = string.Empty;
        private static string _issuer = "Wen.RanChen";
        private static string _audience = "RanChen.Game Studio";

        public static string JwtSecretKey => _secretKey;
        public static string JwtIssuer => _issuer;
        public static string JwtAudience => _audience;

        /// <summary>
        /// 注入 JWT 配置。密钥未配置或不足 32 字节时直接启动失败。
        /// </summary>
        public static void Configure(string? secretKey, string? issuer, string? audience)
        {
            if (string.IsNullOrWhiteSpace(secretKey) || Encoding.UTF8.GetByteCount(secretKey) < 32)
            {
                throw new InvalidOperationException(
                    "JWT 密钥未配置或长度不足：请通过环境变量 WEN_JWT_SECRET 提供至少 32 字节的随机字符串。");
            }

            _secretKey = secretKey!;

            if (!string.IsNullOrWhiteSpace(issuer))
            {
                _issuer = issuer!;
            }

            if (!string.IsNullOrWhiteSpace(audience))
            {
                _audience = audience!;
            }
        }
    }
}
