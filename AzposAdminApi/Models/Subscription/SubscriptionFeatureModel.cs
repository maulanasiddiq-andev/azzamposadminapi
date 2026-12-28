using System.ComponentModel.DataAnnotations;

namespace AzposAdminApi.Models.Subscription
{
    public class SubscriptionFeatureModel : BaseModel
    {
        [Key]
        public string SubscriptionFeatureId { get; set; } = string.Empty;
        
        [Required]
        public string SubscriptionPlanId { get; set; } = string.Empty;
        
        [Required]
        public string SubscriptionPlanNama { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = string.Empty;
        
        [Required]
        public string Feature { get; set; } = string.Empty;
        
        [Required]
        public string Name { get; set; } = string.Empty;
    }
}