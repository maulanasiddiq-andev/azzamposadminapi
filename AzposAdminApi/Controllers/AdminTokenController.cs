using AzposAdminApi.Constants;
using AzposAdminApi.Dtos.AdminIdentity;
using AzposAdminApi.Dtos.Responses;
using AzposAdminApi.Exceptions;
using AzposAdminApi.Helpers;
using AzposAdminApi.Models.Adminidentity;
using AzposAdminApi.Repositories.AdminIdentity;
using AzposAdminApi.Settings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AzposAdminApi.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AdminTokenController : ControllerBase
    {
        private readonly AdminRepository adminRepository;
        private readonly AdminTokenLoginRepository adminTokenLoginRepository;
        private readonly JwtSettings jwtSettings;
        private readonly string adminId = "";
        public AdminTokenController(
            AdminRepository adminRepository,
            IOptions<JwtSettings> jwtSettings,
            AdminTokenLoginRepository adminTokenLoginRepository
        )
        {
            this.adminRepository = adminRepository;
            this.adminTokenLoginRepository = adminTokenLoginRepository;

            this.jwtSettings = jwtSettings.Value;
        }

        [HttpPost]
        public async Task<BaseResponse> LoginAsync([FromBody] AdminLoginDto userLogin)
        {
            try
            {
                if (userLogin is null)
                    throw new KnownException(ErrorMessageConstant.MethodParameterNull);

                var validator = new AdminLoginValidator();
                var results = validator.Validate(userLogin);

                if (!results.IsValid)
                {
                    var errorMessages = results.Errors.Select(a => a.ErrorMessage).ToList();
                    return new BaseResponse(false, data: userLogin, messages: errorMessages);
                }

                var admin = await adminRepository.FindByUsernameAsync(userLogin.Username);
                if (admin is null)
                    throw new KnownException(ErrorMessageConstant.InvalidLogin);

                // adminId = admin.AdminId;

                if (admin.IsLocked == true)
                    throw new KnownException(ErrorMessageConstant.LockedAccount);

                // Password Validation
                var validLogin = await adminRepository.LoginValidationAsync(userLogin);
                if (validLogin == false)
                    throw new KnownException(ErrorMessageConstant.InvalidLogin);

                // var tenant = await tenantRepository.FindActiveByIdAsync(admin.TenantId) ?? throw new KnownException(ErrorMessageConstant.TenantTidakDitemukan);

                var requestOriginUrl = string.IsNullOrEmpty(Request.Headers["Origin"]) ? Request.Headers["Host"].ToString() : Request.Headers["Origin"].ToString();
                string loginUrl = "";

                if (!string.IsNullOrEmpty(requestOriginUrl))
                {
                    string tokenLoginUrl = AuthorizationHelper.GenerateRandomAlphaNumeric();
                    loginUrl = $"{requestOriginUrl}/login?token={tokenLoginUrl}";
                }

                AdminTokenDto tokenDto = await GenerateAndSaveLoginToken(admin, loginUrl);

                //Update last access
                await adminRepository.UpdateLastAccessWithTaskByAdminIdAsync(adminId);

                string message = "";

                // if (tenant != null && admin.IsUseTelegramForLogin)
                // {
                //     string namaAdmin = $"{admin.Nama}, {tenant.Nama}";

                //     telegramNotificationService.SendLoginLink(tenant.TelegramBotId, admin.TelegramChatId, namaAdmin, loginUrl);

                //     tokenDto.NeedTelegramToLogin = true;
                //     tokenDto.IsValidLogin = false;
                //     tokenDto.Token = null;
                //     tokenDto.RefreshToken = null;
                //     message = "Token sudah terkirim ke telegram";
                // }

                // activityLogService.SaveAdminActivityLog(this.GetActionName(), userId, tenantId, tokenDto.ConvertToJson());

                return new BaseResponse(true, tokenDto, message);
            }
            catch (KnownException ex)
            {
                if (ex.IsSaveToLog)
                {
                    // activityLogService.SaveErrorLog(ex, this.GetActionName(), userId, tenantId, userLogin.ConvertToJson());
                }

                return new BaseResponse(false, ex.Message);
            }
            catch (Exception)
            {
                // activityLogService.SaveErrorLog(ex, this.GetActionName(), userId, tenantId, userLogin.ConvertToJson());
                return new BaseResponse(false, ErrorMessageConstant.UnknowException);
            }
        }

        private async Task<AdminTokenDto> GenerateAndSaveLoginToken(AdminModel user, string loginUrl)
        {
            // var roles = await userRoleRepository.FindRoleNamesByAdminIdAsync(user.AdminId);
            // var roleIds = await userRoleRepository.FindRoleIdsByAdminIdAsync(user.AdminId);

            // var roleModulNames = await roleRepository.GetRoleModulNameByRoleIds(roleIds, user.TenantId);

            DateTime expiredToken = DateTime.UtcNow.AddHours(jwtSettings.TokenExpirationInHour);

            var userAgent = string.IsNullOrEmpty(Request.Headers["Admin-Agent"]) ? "" : Request.Headers["Admin-Agent"].ToString();

            var jwtToken = AuthorizationHelper.GenerateJWTToken(jwtSettings, expiredToken, user);

            //Save AdminTokenLogin
            var userTokenLogin = new AdminTokenLoginModel
            {
                AdminId = user.AdminId,
                IsAllowAccess = true,
                ExiredToken = expiredToken,
                Token = jwtToken,
                UrlLoginToken = loginUrl,
                Browser = "Unknow",
                Device = "Unknow",
                OsVersion = "Unknow",
                Location = "Unknow",
                AdminAgent = userAgent,
                RecordStatus = RecordStatusConstant.Active,
                CreatedBy = user.AdminId,
                ModifiedBy = user.AdminId,
                RefreshToken = AuthorizationHelper.GenerateRandomAlphaNumeric(),
                ExpiredRefreshToken = DateTime.UtcNow.AddHours(jwtSettings.RefreshTokenExpirationInHour),
                CreatedTime = DateTime.UtcNow,
                ModifiedTime = DateTime.UtcNow,
                Deskripsi = "",
            };

            await adminTokenLoginRepository.CreateAsync(userTokenLogin);

            AdminTokenDto tokenDto = new()
            {
                NeedTelegramToLogin = false,
                IsValidLogin = true,
                Token = jwtToken,
                RefreshToken = userTokenLogin.RefreshToken,
                RefreshTokenExpiryTime = userTokenLogin.ExpiredRefreshToken.Value
            };

            return tokenDto;
        }
    }
}