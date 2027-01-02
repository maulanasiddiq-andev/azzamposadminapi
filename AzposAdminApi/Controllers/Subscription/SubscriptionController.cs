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

        [HttpGet("search")]
        public Task<BaseResponse> SearchSortFilterPagingAsync([FromQuery] SearchSortFilterPagingDto filter) =>
            ExecuteAsync(async () =>
                new BaseResponse(true, await subscriptionRepository.SearchSortFilterPagingAsync(filter)));

        [HttpGet("getbyid/{id}")]
        public Task<BaseResponse> GetByIdAsync(string id) =>
            ExecuteAsync(async () => Found(await subscriptionRepository.FindByIdWithFeaturesAsync(id)));

        [HttpGet("getbyidwithfeatures/{id}")]
        public Task<BaseResponse> GetByIdWithFeaturesAsync(string id) =>
            ExecuteAsync(async () => Found(await subscriptionRepository.FindByIdWithAssignUnassignFeaturesAsync(id)));

        [HttpPost]
        public Task<BaseResponse> PostAsync([FromBody] SubscriptionPlanDto dto) =>
            ExecuteAsync(async () =>
            {
                var errors = Validate(dto);
                if (errors.Count > 0)
                    return new BaseResponse(false, data: dto, messages: errors);

                var plan = new SubscriptionPlanModel
                {
                    Nama = dto.Nama,
                    Harga = dto.Harga,
                    MasaAktif = dto.MasaAktif,
                    IsTrial = dto.IsTrial,
                    RecordStatus = dto.RecordStatus,
                    Deskripsi = dto.Deskripsi
                };

                await subscriptionRepository.CreateAsync(plan, dto.Features);

                return new BaseResponse(true, plan, "Subscription Plan Berhasil Ditambahkan");
            });

        [HttpGet("getallwithfeatures")]
        public Task<BaseResponse> GetAllWithFeaturesAsync() =>
            ExecuteAsync(async () => new BaseResponse(true, data: await subscriptionRepository.GetAllWithFeaturesAsync()));

        [HttpPut("{id}")]
        public Task<BaseResponse> PutAsync(string id, [FromBody] SubscriptionPlanDto dto) =>
            ExecuteAsync(async () =>
            {
                var errors = Validate(dto);
                if (errors.Count > 0)
                    return new BaseResponse(false, data: dto, messages: errors);

                await subscriptionRepository.UpdateAsync(id, dto);

                return new BaseResponse(true, "Subscription Plan Berhasil Diedit");
            });

        [HttpDelete("{id}")]
        public Task<BaseResponse> DeleteAsync(string id) =>
            ExecuteAsync(async () =>
            {
                await subscriptionRepository.DeleteAsync(id);

                return new BaseResponse(true, "Subscription Plan Berhasil Dihapus");
            });

        [HttpGet("features")]
        public Task<BaseResponse> GetAllFeaturesAsync() =>
            ExecuteAsync(() => Task.FromResult(
                new BaseResponse(true, data: subscriptionRepository.GetAllFeatures())));

        private static List<string> Validate(SubscriptionPlanDto dto) =>
            new SubscriptionPlanValidator().Validate(dto).Errors.Select(a => a.ErrorMessage).ToList();

        private static BaseResponse Found(SubscriptionPlanDto? dto) =>
            dto is null
                ? new BaseResponse(false, ErrorMessageConstant.ItemNotFound.ReplaceData("Subscription Plan"))
                : new BaseResponse(true, dto);

        private static async Task<BaseResponse> ExecuteAsync(Func<Task<BaseResponse>> action)
        {
            try
            {
                return await action();
            }
            catch (KnownException ex)
            {
                return new BaseResponse(false, ex.Message);
            }
            catch (Exception)
            {
                // TODO: activity log
                return new BaseResponse(false, ErrorMessageConstant.UnknowException);
            }
        }
    }
}