using System.ComponentModel.DataAnnotations;

namespace AzposAdminApi.Models.Subscription
{
    public class TenantSubscriptionModel : BaseModel
    {
        [Key]
        public string TenantSubscriptionId { get; set; } = string.Empty;

        [Required]
        public string TenantId { get; set; } = string.Empty;

        [Required]
        public string SubscriptionPlanId { get; set; } = string.Empty;

        public int MasaAktif { get; set; }

        public DateTime ActiveFromDate { get; set; }

        public DateTime ActiveUntilDate { get; set; }
    }
}

