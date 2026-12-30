using AzposAdminApi.Models.Adminidentity;
using AzposAdminApi.Models.Subscription;
using Microsoft.EntityFrameworkCore;

namespace AzposAdminApi.Models
{
    public class AzposAdminDBContext : DbContext
    {
        public AzposAdminDBContext(DbContextOptions<AzposAdminDBContext> options) : base(options) {}
        
        public DbSet<AdminModel> Admin { get; set; }
        public DbSet<AdminTokenLoginModel> AdminTokenLogin { get; set; }

        public DbSet<SubscriptionPlanModel> SubscriptionPlan { get; set; }
        public DbSet<SubscriptionFeatureModel> SubscriptionFeature { get; set; }
        public DbSet<TenantSubscriptionModel> TenantSubscription { get; set; }
    }
}