namespace AzposAdminApi.Dtos.Subscription
{
    public class SelectFeatureDto
    {
        public string Category { get; set; } = string.Empty;
        public string Feature { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsSelected { get; set; }
    }
}