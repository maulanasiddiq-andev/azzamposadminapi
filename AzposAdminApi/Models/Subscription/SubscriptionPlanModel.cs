using System.ComponentModel.DataAnnotations;

namespace AzposAdminApi.Models.Subscription
{
    public class SubscriptionPlanModel : BaseModel
    {
        [Key]
        public string SubscriptionPlanId { get; set; } = string.Empty;

        [Required]
        public string Nama { get; set; } = string.Empty;

        [Required]
        public int Harga { get; set; }

        [Required]
        public int MasaAktif { get; set; }

        public bool IsTrial { get; set; }
    }
}