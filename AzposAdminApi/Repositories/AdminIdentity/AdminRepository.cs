using AzposAdminApi.Constants;
using AzposAdminApi.Dtos.AdminIdentity;
using AzposAdminApi.Exceptions;
using AzposAdminApi.Extensions;
using AzposAdminApi.Helpers;
using AzposAdminApi.Models;
using AzposAdminApi.Models.Adminidentity;
using Microsoft.EntityFrameworkCore;

namespace AzposAdminApi.Repositories.AdminIdentity
{
    public class AdminRepository
    {
        private readonly AzposAdminDBContext azposAdminDBContext;
        private readonly PasswordHasherHelper passwordHasherHelper;
        private readonly ActionModelHelper actionModelHelper;
        private readonly string adminId = "";
        public AdminRepository(AzposAdminDBContext azposAdminDBContext)
        {
            this.azposAdminDBContext = azposAdminDBContext;
            passwordHasherHelper = new PasswordHasherHelper();
            actionModelHelper = new ActionModelHelper();
        }

        public async Task<AdminModel?> FindByIdAsync(string id)
        {
            AdminModel? admin = await azposAdminDBContext.Admin.AsNoTracking()
                .SingleOrDefaultAsync(a => a.AdminId.Equals(id));

            return admin;
        }

        public async Task<AdminModel?> FindByUsernameAsync(string username)
        {
            AdminModel? admin = await azposAdminDBContext.Admin
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Username.ToLower().Equals(username.ToLower()));
            
            return admin;
        }

        public async Task<bool> LoginValidationAsync(AdminLoginDto userLogin)
        {
            if (userLogin is null)
            {
                throw new KnownException(ErrorMessageConstant.InvalidLogin);
            }

            AdminModel? user = await FindByUsernameAsync(userLogin.Username);

            if (user is null)
            {
                throw new KnownException(ErrorMessageConstant.InvalidLogin);
            }

            // Password Validation
            bool isValidPassword = passwordHasherHelper.IsValidPassword(user.HashPassword, userLogin.Password);

            if (!isValidPassword)
            {
                // Update Failed Count
                await AddAccessFailedCount(userLogin.Username);
            }

            return isValidPassword;
        }

        public async Task AddAccessFailedCount(string username)
        {
            AdminModel? existUser = await FindByUsernameAsync(username);

            if (existUser is null)
            {
                throw new KnownException(ErrorMessageConstant.ItemNotFound.ReplaceData("Admin"));
            }

            existUser.AccessFailedCount += 1;

            if (existUser.AccessFailedCount == AuthConstant.MaximumAccessFailed)
            {
                existUser.IsLocked = true;
            }

            actionModelHelper.AssignUpdateModel(existUser, adminId);

            azposAdminDBContext.Update(existUser);
            await azposAdminDBContext.SaveChangesAsync();
        }

        public Task UpdateLastAccessWithTaskByAdminIdAsync(string userId)
        {
            Task updateTask = Task.Run(async () =>
            {
                try
                {
                    await UpdateLastAccessByAdminId(userId);
                }
                catch { }
            });

            updateTask.Wait();

            return Task.CompletedTask;
        }

        public async Task UpdateLastAccessByAdminId(string userId)
        {
            AdminModel? existUser = await FindByIdAsync(userId);

            if (existUser is null)
            {
                throw new KnownException(ErrorMessageConstant.ItemNotFound.ReplaceData("User"));
            }

            existUser.LastAccessDate = DateTime.UtcNow;

            actionModelHelper.AssignUpdateModel(existUser, userId);

            azposAdminDBContext.Update(existUser);
            await azposAdminDBContext.SaveChangesAsync();
            azposAdminDBContext.Entry(existUser).State = EntityState.Detached;
        }
    }
}