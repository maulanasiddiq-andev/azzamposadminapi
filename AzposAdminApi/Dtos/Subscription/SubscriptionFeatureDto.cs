namespace AzposAdminApi.Dtos.Subscription
{
    public class SubscriptionFeatureDto
    {
        public SubscriptionFeatureDto(string category, string feature, string name)
        {
            Category = category;
            Feature = feature;
            Name = name;
        }
        public string Category { get; set; }
        public string Feature { get; set; }
        public string Name { get; set; }
    }
}