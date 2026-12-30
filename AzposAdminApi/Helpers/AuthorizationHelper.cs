using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using AzposAdminApi.Settings;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using AzposAdminApi.Models.Adminidentity;
using System.Security.Claims;

namespace AzposAdminApi.Helpers
{
    public class AuthorizationHelper
    {
        public static string GenerateJWTToken(JwtSettings jwtSettings, DateTime tokenExpiredTime, AdminModel admin)
        {
            var secureKey = Encoding.UTF8.GetBytes(jwtSettings.Key);

            var securityKey = new SymmetricSecurityKey(secureKey);
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha512);

            var jwtTokenHandler = new JwtSecurityTokenHandler();

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, admin.AdminId),
                    // new Claim(ClaimTypes.Sid, tenant.TenantId),
                    new Claim("username", admin.Username),

                    // the JTI is used for our refresh token
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),

                    //CRM
                    new Claim("UserId", admin.AdminId),
                    // new Claim("TenantId", admin.TenantId),
                }),

                Expires = tokenExpiredTime,
                Audience = jwtSettings.Audience,
                Issuer = jwtSettings.Issuer,
                SigningCredentials = credentials
            };


            // tokenDescriptor.Subject.AddClaims(AuthorizationHelper.BuildUserRoleClaims(roles));
            // tokenDescriptor.Subject.AddClaims(AuthorizationHelper.BuildUserRoleModulClaims(roleModulNames));

            var token = jwtTokenHandler.CreateToken(tokenDescriptor);
            var jwtToken = jwtTokenHandler.WriteToken(token);

            return jwtToken;
        }
        
        public static string GenerateRandomAlphaNumeric()
        {
            byte[] randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            string token = Convert.ToBase64String(randomNumber);

            var result = Regex.Replace(token, "[^a-zA-Z0-9]", String.Empty);

            return result;
        }        
    }
}