using AutoMapper;
using AzposAdminApi.Dtos.Subscription;
using AzposAdminApi.Models.Subscription;

namespace AzposAdminApi.MappingProfiles.Subscription
{
    public class SubscriptionFeatureMappingProfile : Profile
    {
        public SubscriptionFeatureMappingProfile()
        {
            CreateMap<SubscriptionFeatureModel, SubscriptionFeatureDto>();
            CreateMap<SubscriptionFeatureDto, SubscriptionFeatureModel>();
        }
    }
}