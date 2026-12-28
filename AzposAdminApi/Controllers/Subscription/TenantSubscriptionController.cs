using AutoMapper;
using AzposAdminApi.Constants;
using AzposAdminApi.Dtos.Responses;
using AzposAdminApi.Dtos.Subscription;
using AzposAdminApi.Exceptions;
using AzposAdminApi.Repositories.Subscription;
using Microsoft.AspNetCore.Mvc;

namespace AzposAdminApi.Controllers.Subscription
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class TenantSubscriptionController : ControllerBase
    {
        private readonly TenantSubscriptionRepository tenantSubscriptionRepository;
        private readonly IMapper imapper;

        public TenantSubscriptionController(
            TenantSubscriptionRepository tenantSubscriptionRepository,
            IMapper imapper
        )
        {
            this.tenantSubscriptionRepository = tenantSubscriptionRepository;
            this.imapper = imapper;
        }

        [HttpPost]
        public async Task<BaseResponse> PostAsync([FromBody] TenantSubscriptionRegisterDto tenantSubscription)
        {
            try
            {
                if (tenantSubscription is null)
                    throw new KnownException(ErrorMessageConstant.MethodParameterNull);

                var validator = new TenantSubscriptionAddValidator();
                var results = validator.Validate(tenantSubscription);

                if (!results.IsValid)
                {
                    var errorMessages = results.Errors.Select(a => a.ErrorMessage).ToList();
                    return new BaseResponse(false, data: tenantSubscription, messages: errorMessages);
                }

                // var tenantModel = imapper.Map<TenantModel>(request.Tenant);
                // SubscriptionPlanModel? planModel = null;
                // if (request.SubscriptionPlan != null)
                // {
                //     planModel = imapper.Map<SubscriptionPlanModel>(request.SubscriptionPlan);
                // }

                // var model = new TenantSubscriptionModel
                // {
                //     Tenant = tenantModel,
                //     SubscriptionPlan = planModel,
                //     SubscriptionPlanId = request.SubscriptionPlanId
                // };

                var result = await tenantSubscriptionRepository.CreateTenantWithSubscriptionAsync(tenantSubscription);
                var resultDto = imapper.Map<TenantSubscriptionDto>(result);

                return new BaseResponse(true, resultDto, "Tenant dan Subscription Plan Berhasil Dibuat");
            }
            catch (KnownException ex)
            {
                return new BaseResponse(false, ex.Message);
            }
            catch (Exception)
            {
                return new BaseResponse(false, ErrorMessageConstant.UnknowException);
            }
        }
    }
}

