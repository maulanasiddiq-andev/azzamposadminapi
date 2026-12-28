using AutoMapper;
using AzposAdminApi.Dtos.Subscription;
using AzposAdminApi.Models.Subscription;

namespace AzposAdminApi.MappingProfiles.Subscription
{
    public class TenantSubscriptionMappingProfile : Profile
    {
        public TenantSubscriptionMappingProfile()
        {
            CreateMap<TenantSubscriptionModel, TenantSubscriptionDto>();
            CreateMap<TenantSubscriptionDto, TenantSubscriptionModel>();
            // CreateMap<TenantSubscriptionModel, TenantSubscriptionRegisterDto>()
            //     .ForMember(dest => dest.Tenant, opt => opt.MapFrom(src => src.Tenant))
            //     .ForMember(dest => dest.SubscriptionPlan, opt => opt.MapFrom(src => src.SubscriptionPlan))
            //     .ForMember(dest => dest.SubscriptionPlanId, opt => opt.MapFrom(src => src.SubscriptionPlanId))
            //     .ForMember(dest => dest.TenantId, opt => opt.MapFrom(src => src.TenantId));

            // CreateMap<TenantSubscriptionRegisterDto, TenantSubscriptionModel>()
            //     .ForMember(dest => dest.Tenant, opt => opt.MapFrom(src => src.Tenant))
            //     .ForMember(dest => dest.SubscriptionPlan, opt => opt.MapFrom(src => src.SubscriptionPlan))
            //     .ForMember(dest => dest.SubscriptionPlanId, opt => opt.MapFrom(src => src.SubscriptionPlanId))
            //     .ForMember(dest => dest.TenantId, opt => opt.MapFrom(src => src.TenantId));
        }
    }
}

