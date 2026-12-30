using AzposAdminApi.Constants;
using AzposAdminApi.Exceptions;
using AzposAdminApi.Extensions;
using AzposAdminApi.Helpers;
using AzposAdminApi.Models;
using AzposAdminApi.Models.Adminidentity;

namespace AzposAdminApi.Repositories.AdminIdentity
{
    public class AdminTokenLoginRepository
    {
        private readonly ActionModelHelper actionModelHelper;
        private readonly AzposAdminDBContext azposAdminDBContext;
        private readonly string tableName = "AdminTokenLogin";
        public AdminTokenLoginRepository(
            AzposAdminDBContext azposAdminDBContext
        )
        {
            this.azposAdminDBContext = azposAdminDBContext;
            actionModelHelper = new ActionModelHelper();
        }
        
        public async Task CreateAsync(AdminTokenLoginModel adminTokenLogin)
        {
            if (adminTokenLogin is null)
            {
                throw new KnownException(ErrorMessageConstant.ItemNotFound.ReplaceData("Admin Token"));
            }

            actionModelHelper.AssignCreateModel(adminTokenLogin, tableName, adminTokenLogin.AdminId, "");

            azposAdminDBContext.Add(adminTokenLogin);
            await azposAdminDBContext.SaveChangesAsync();
        }        
    }
}