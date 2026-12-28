using AzposAdminApi.Constants;
using AzposAdminApi.Dtos.Requests;
using AzposAdminApi.Dtos.Responses;
using AzposAdminApi.Dtos.Subscription;
using AzposAdminApi.Exceptions;
using AzposAdminApi.Extensions;
using AzposAdminApi.Models.Subscription;
using AzposAdminApi.Repositories.Subscription;
using Microsoft.AspNetCore.Mvc;

namespace AzposAdminApi.Controllers.Subscription
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class SubscriptionController : ControllerBase
    {
        private readonly SubscriptionRepository subscriptionRepository;
        public SubscriptionController(SubscriptionRepository subscriptionRepository)
        {
            this.subscriptionRepository = subscriptionRepository;
        }

        [Route("search")]
        [HttpGet]
        public async Task<BaseResponse> SearchSortFilterPagingAsync([FromQuery] SearchSortFilterPagingDto searchSortFilter)
        {
            try
            {
                if (searchSortFilter is null)
                    throw new KnownException(ErrorMessageConstant.MethodParameterNull);

                var listSubscriptionPlan = await subscriptionRepository.SearchSortFilterPagingAsync(searchSortFilter);

                return new BaseResponse(true, listSubscriptionPlan);
            }
            catch (KnownException ex)
            {
                // if (ex.IsSaveToLog)
                // {
                //     activityLogService.SaveErrorLog(ex, this.GetActionName(), this.GetUserId(), this.GetTenantId(), searchSortFilter.ConvertToJson());
                // }

                return new BaseResponse(false, ex.Message);
            }
            catch (Exception)
            {
                // activityLogService.SaveErrorLog(ex, this.GetActionName(), this.GetUserId(), this.GetTenantId(), searchSortFilter.ConvertToJson());

                return new BaseResponse(false, ErrorMessageConstant.UnknowException);
            }
        }

        [HttpPost]
        public async Task<BaseResponse> PostAsync([FromBody] SubscriptionPlanDto subscriptionPlan)
        {
            try
            {
                if (subscriptionPlan is null)
                    throw new KnownException(ErrorMessageConstant.MethodParameterNull);

                var validator = new SubscriptionPlanAddValidator();
                var results = validator.Validate(subscriptionPlan);

                if (!results.IsValid)
                {
                    var errorMessages = results.Errors.Select(a => a.ErrorMessage).ToList();
                    return new BaseResponse(false, data: subscriptionPlan, messages: errorMessages);
                }

                var newSubscriptionPlan = new SubscriptionPlanModel()
                {
                    Harga = subscriptionPlan.Harga,
                    MasaAktif = subscriptionPlan.MasaAktif,
                    Nama = subscriptionPlan.Nama,
                    IsTrial = subscriptionPlan.IsTrial,
                    RecordStatus = subscriptionPlan.RecordStatus,
                    Deskripsi = subscriptionPlan.Deskripsi
                };

                await subscriptionRepository.CreateAsync(newSubscriptionPlan);

                // activityLogService.SaveUserActivityLog(this.GetActionName(), this.GetUserId(),
                // this.GetTenantId(), newTenant.ConvertToJson());

                return new BaseResponse(true, newSubscriptionPlan, "Subscription Plan Berhasil Ditambahkan");
            }
            catch (KnownException ex)
            {
                if (ex.IsSaveToLog)
                {
                    // activityLogService.SaveErrorLog(ex, this.GetActionName(), this.GetUserId(), this.GetTenantId(), tenant.ConvertToJson());
                }

                return new BaseResponse(false, ex.Message);
            }
            catch (Exception)
            {
                // activityLogService.SaveErrorLog(ex, this.GetActionName(), this.GetUserId(), this.GetTenantId());

                return new BaseResponse(false, ErrorMessageConstant.UnknowException);
            }
        }

        [HttpGet("getbyid/{id}")]
        public async Task<BaseResponse> GetByIdAsync(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                    throw new KnownException(ErrorMessageConstant.MethodParameterNull);

                var subscriptionPlan = await subscriptionRepository.FindByIdWithFeaturesAsync(id);

                if (subscriptionPlan is null)
                    throw new KnownException(ErrorMessageConstant.ItemNotFound.ReplaceData("Subscription Plan"));

                return new BaseResponse(true, subscriptionPlan);
            }
            catch (KnownException ex)
            {
                // if (ex.IsSaveToLog)
                // {
                //     activityLogService.SaveErrorLog(ex, this.GetActionName(), this.GetUserId(), this.GetTenantId());
                // }

                return new BaseResponse(false, ex.Message);
            }
            catch (Exception)
            {
                // activityLogService.SaveErrorLog(ex, this.GetActionName(), this.GetUserId(), this.GetTenantId());

                return new BaseResponse(false, ErrorMessageConstant.UnknowException);
            }
        }

        [HttpGet("getbyidwithfeatures/{id}")]
        public async Task<BaseResponse> GetByIdWithFeaturesAsync(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                    throw new KnownException(ErrorMessageConstant.MethodParameterNull);

                var subscriptionPlan = await subscriptionRepository.FindByIdWithAssignUnassignFeaturesAsync(id);

                if (subscriptionPlan is null)
                    throw new KnownException(ErrorMessageConstant.ItemNotFound.ReplaceData("Subscription Plan"));

                return new BaseResponse(true, subscriptionPlan);
            }
            catch (KnownException ex)
            {
                // if (ex.IsSaveToLog)
                // {
                //     activityLogService.SaveErrorLog(ex, this.GetActionName(), this.GetUserId(), this.GetTenantId());
                // }

                return new BaseResponse(false, ex.Message);
            }
            catch (Exception)
            {
                // activityLogService.SaveErrorLog(ex, this.GetActionName(), this.GetUserId(), this.GetTenantId());

                return new BaseResponse(false, ErrorMessageConstant.UnknowException);
            }
        }

        [HttpPut("updatefeatures/{id}")]
        public async Task<BaseResponse> UpdateFeaturesAsync(string id, [FromBody] SubscriptionPlanWithFeatureDto subscriptionPlan)
        {
            try
            {
                if (subscriptionPlan is null)
                    throw new KnownException(ErrorMessageConstant.MethodParameterNull);
                
                var validator = new SubscriptionPlanWithFeatureDtoValidator();
                var results = validator.Validate(subscriptionPlan);

                if (!results.IsValid)
                {
                    var errorMessages = results.Errors.Select(a => a.ErrorMessage).ToList();
                    return new BaseResponse(false, data: subscriptionPlan, messages: errorMessages);
                }

                var subscriptionPlanExisting = await subscriptionRepository.FindByIdAsync(id);

                if (subscriptionPlanExisting is null)
                    throw new KnownException(ErrorMessageConstant.ItemNotFound.ReplaceData("Subscription Plan"));

                await subscriptionRepository.UpdateRoleModulByListModuleAsync(subscriptionPlan);

                return new BaseResponse(true, "Fitur Subscription Berhasil Diedit");
            }
            catch (KnownException ex)
            {
                // if (ex.IsSaveToLog)
                // {
                //     activityLogService.SaveErrorLog(ex, this.GetActionName(), this.GetUserId(), this.GetTenantId());
                // }

                return new BaseResponse(false, ex.Message);
            }
            catch (Exception)
            {
                // activityLogService.SaveErrorLog(ex, this.GetActionName(), this.GetUserId(), this.GetTenantId());
                return new BaseResponse(false, ErrorMessageConstant.UnknowException);
            }
        }

        [HttpGet("features")]
        public async Task<BaseResponse> GetAllFeaturesAsync()
        {
            try
            {
                var features = subscriptionRepository.GetAllFeatures();
                return new BaseResponse(true, data: features);
            }
            catch (Exception)
            {
                return new BaseResponse(false, ErrorMessageConstant.UnknowException);
            }
        }
    }
}