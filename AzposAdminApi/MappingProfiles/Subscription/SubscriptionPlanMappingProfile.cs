using AutoMapper;
using AzposAdminApi.Dtos.Subscription;
using AzposAdminApi.Models.Subscription;

namespace AzposAdminApi.MappingProfiles.Subscription
{
    public class SubscriptionPlanMappingProfile : Profile
    {
        public SubscriptionPlanMappingProfile()
        {
            CreateMap<SubscriptionPlanModel, SubscriptionPlanDto>()
                .ForMember(d => d.Features, o => o.Ignore());

            CreateMap<SubscriptionFeatureModel, SelectFeatureDto>()
                .ForMember(d => d.IsSelected, o => o.MapFrom(_ => true));
        }
    }
}