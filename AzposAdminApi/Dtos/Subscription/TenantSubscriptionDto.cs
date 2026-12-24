namespace AzposAdminApi.Dtos.Subscription
{
    public class TenantSubscriptionDto : BaseDto
    {
        public string TenantSubscriptionId { get; set; } = string.Empty;
        public string TenantId { get; set; } = string.Empty;
        public string SubscriptionPlanId { get; set; } = string.Empty;
        public int MasaAktif { get; set; }
        public DateTime ActiveFromDate { get; set; }
        public DateTime ActiveUntilDate { get; set; }
    }
}