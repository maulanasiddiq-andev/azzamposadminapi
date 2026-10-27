using FluentValidation;

namespace AzposAdminApi.Dtos.Subscription
{
    public class SubscriptionPlanWithFeatureDto
    {
        public string SubscriptionPlanId { get; set; } = string.Empty;
        public string Nama { get; set; } = string.Empty;
        public List<SelectFeatureDto> Features { get; set; } = new List<SelectFeatureDto>();
    }

    public class SubscriptionPlanWithFeatureDtoValidator : AbstractValidator<SubscriptionPlanWithFeatureDto>
    {
        public SubscriptionPlanWithFeatureDtoValidator()
        {
            RuleFor(x => x.Nama).NotEmpty();
        }
    }
}