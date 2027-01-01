using AutoMapper;
using AzposAdminApi.Constants;
using AzposAdminApi.Dtos.Requests;
using AzposAdminApi.Dtos.Responses;
using AzposAdminApi.Dtos.Subscription;
using AzposAdminApi.Exceptions;
using AzposAdminApi.Extensions;
using AzposAdminApi.Helpers;
using AzposAdminApi.Helpers.Subscription;
using AzposAdminApi.Models;
using AzposAdminApi.Models.Subscription;
using Microsoft.EntityFrameworkCore;

namespace AzposAdminApi.Repositories.Subscription
{
    public class SubscriptionRepository
    {
        private readonly AzposAdminDBContext dBContext;
        private readonly IMapper imapper;
        private readonly ActionModelHelper actionModelHelper = new ActionModelHelper();

        public SubscriptionRepository(AzposAdminDBContext dBContext, IMapper imapper)
        {
            this.dBContext = dBContext;
            this.imapper = imapper;
        }

        private IQueryable<SubscriptionPlanModel> Plans =>
            dBContext.SubscriptionPlan.Where(a => a.RecordStatus != RecordStatusConstant.Deleted);

        public async Task CreateAsync(SubscriptionPlanModel subscriptionPlan, List<SelectFeatureDto>? features)
        {
            // This generates SubscriptionPlanId, which the features need
            actionModelHelper.AssignCreateModel(subscriptionPlan, "SubscriptionPlan", "", null);

            dBContext.Add(subscriptionPlan);
            AddFeatures(subscriptionPlan, features);

            // One save, so the plan and features succeed or fail together
            await dBContext.SaveChangesAsync();
        }

        private void AddFeatures(SubscriptionPlanModel plan, List<SelectFeatureDto>? features)
        {
            if (features is null)
                return;

            var allFeatures = FeatureMappingHelper.GetAllFeatures().ToDictionary(f => f.Name);

            foreach (var name in features.Where(f => f.IsSelected).Select(f => f.Name).Distinct())
            {
                if (!allFeatures.TryGetValue(name, out var feature))
                    throw new KnownException(ErrorMessageConstant.WrongFormat);

                var model = new SubscriptionFeatureModel
                {
                    SubscriptionPlanId = plan.SubscriptionPlanId,
                    SubscriptionPlanNama = plan.Nama,
                    Category = feature.Category,
                    Feature = feature.Feature,
                    Name = feature.Name,
                    RecordStatus = RecordStatusConstant.Active
                };

                actionModelHelper.AssignCreateModel(model, "SubscriptionFeature", "Admin", null);
                dBContext.Add(model);
            }
        }

        // List page: no features
        public async Task<SearchSortPagingResponseDto> SearchSortFilterPagingAsync(SearchSortFilterPagingDto filter)
        {
            var query = Plans;

            string? recordStatus = filter.RecordStatus;
            if (!string.IsNullOrEmpty(recordStatus)
                && !recordStatus.Equals(RecordStatusConstant.All, StringComparison.OrdinalIgnoreCase)
                && !recordStatus.Equals(RecordStatusConstant.ActiveInActive, StringComparison.OrdinalIgnoreCase))
            {
                string status = recordStatus.ToLower();
                query = query.Where(a => a.RecordStatus.ToLower() == status);
            }

            if (!string.IsNullOrEmpty(filter.Search))
            {
                string search = filter.Search.ToLower();
                query = query.Where(a => a.Nama.ToLower().Contains(search));
            }

            bool asc = string.IsNullOrEmpty(filter.SortDir) || filter.SortDir.ToLower() == "asc";

            var ordered = filter.SortBy?.ToLower() switch
            {
                "deskripsi" => asc ? query.OrderBy(a => a.Deskripsi) : query.OrderByDescending(a => a.Deskripsi),
                "recordstatus" => asc ? query.OrderBy(a => a.RecordStatus) : query.OrderByDescending(a => a.RecordStatus),
                _ => asc ? query.OrderBy(a => a.Nama) : query.OrderByDescending(a => a.Nama)
            };

            int totalItem = filter.IsCount ? await query.CountAsync() : 0;

            var plans = await ordered.ThenBy(a => a.SubscriptionPlanId)
                .Skip(filter.PageIndex * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return new SearchSortPagingResponseDto
            {
                Items = imapper.Map<List<SubscriptionPlanDto>>(plans),
                TotalItem = totalItem,
                CurrentPage = filter.PageIndex,
                PageSize = filter.PageSize
            };
        }

        // Registration page: active plans with their features, cheapest first
        public async Task<List<SubscriptionPlanDto>> GetAllWithFeaturesAsync()
        {
            var plans = await Plans
                .Where(a => a.RecordStatus == RecordStatusConstant.Active)
                .OrderBy(a => a.Harga).ThenBy(a => a.Nama)
                .ToListAsync();

            var planIds = plans.Select(a => a.SubscriptionPlanId).ToList();

            // One query for all features, to avoid one query per plan
            var features = await dBContext.SubscriptionFeature
                .Where(a => planIds.Contains(a.SubscriptionPlanId)
                            && a.RecordStatus == RecordStatusConstant.Active)
                .OrderBy(a => a.Category).ThenBy(a => a.Feature)
                .ToListAsync();

            var featuresByPlan = features.ToLookup(a => a.SubscriptionPlanId);

            var result = imapper.Map<List<SubscriptionPlanDto>>(plans);
            foreach (var plan in result)
                plan.Features = imapper.Map<List<SelectFeatureDto>>(featuresByPlan[plan.SubscriptionPlanId].ToList());

            return result;
        }

        // Detail page: assigned features only
        public async Task<SubscriptionPlanDto?> FindByIdWithFeaturesAsync(string id)
        {
            var plan = await Plans.SingleOrDefaultAsync(a => a.SubscriptionPlanId == id);
            if (plan is null)
                return null;

            var dto = imapper.Map<SubscriptionPlanDto>(plan);
            dto.Features = imapper.Map<List<SelectFeatureDto>>(await GetAssignedFeaturesAsync(id));

            return dto;
        }

        // Edit page: assigned and unassigned features
        public async Task<SubscriptionPlanDto?> FindByIdWithAssignUnassignFeaturesAsync(string id)
        {
            var plan = await Plans.SingleOrDefaultAsync(a => a.SubscriptionPlanId == id);
            if (plan is null)
                return null;

            var assigned = (await GetAssignedFeaturesAsync(id)).Select(a => a.Name).ToHashSet();

            var dto = imapper.Map<SubscriptionPlanDto>(plan);
            dto.Features = FeatureMappingHelper.GetAllFeatures()
                .Select(f => new SelectFeatureDto
                {
                    Category = f.Category,
                    Feature = f.Feature,
                    Name = f.Name,
                    IsSelected = assigned.Contains(f.Name)
                })
                .OrderBy(f => f.Category).ThenBy(f => f.Feature)
                .ToList();

            return dto;
        }

        // Metadata and features in one save
        public async Task UpdateAsync(string id, SubscriptionPlanDto dto)
        {
            if (dto.Features is null)
                throw new KnownException(ErrorMessageConstant.MethodParameterNull);

            if (!string.IsNullOrEmpty(dto.RecordStatus)
                && dto.RecordStatus != RecordStatusConstant.Active
                && dto.RecordStatus != RecordStatusConstant.InActive)
                throw new KnownException(ErrorMessageConstant.WrongFormat);

            // AsTracking is required: your context defaults to NoTracking
            var plan = await Plans.AsTracking().SingleOrDefaultAsync(a => a.SubscriptionPlanId == id);
            if (plan is null)
                throw new KnownException(ErrorMessageConstant.ItemNotFound.ReplaceData("Subscription Plan"));

            // Reject the update if someone else changed the plan in the meantime
            dBContext.Entry(plan).Property(a => a.Version).OriginalValue = dto.Version;

            plan.Nama = dto.Nama;
            plan.Harga = dto.Harga;
            plan.MasaAktif = dto.MasaAktif;
            plan.IsTrial = dto.IsTrial;
            plan.Deskripsi = dto.Deskripsi;
            if (!string.IsNullOrEmpty(dto.RecordStatus))
                plan.RecordStatus = dto.RecordStatus;

            actionModelHelper.AssignUpdateModel(plan, "Admin");

            dBContext.RemoveRange(await GetAssignedFeaturesAsync(id));

            AddFeatures(plan, dto.Features);

            await SaveWithConcurrencyCheckAsync();
        }

        // Soft delete
        public async Task DeleteAsync(string id)
        {
            var plan = await Plans.AsTracking().SingleOrDefaultAsync(a => a.SubscriptionPlanId == id);
            if (plan is null)
                throw new KnownException(ErrorMessageConstant.ItemNotFound.ReplaceData("Subscription Plan"));

            bool inUse = await dBContext.TenantSubscription
                .AnyAsync(a => a.SubscriptionPlanId == id && a.ActiveUntilDate > DateTime.UtcNow);
            if (inUse)
                throw new KnownException(ErrorMessageConstant.ItemAlreadyUsed);

            actionModelHelper.AssignDeleteModel(plan, "Admin");

            await SaveWithConcurrencyCheckAsync();
        }

        public List<SubscriptionFeatureDto> GetAllFeatures() => FeatureMappingHelper.GetAllFeatures();

        private Task<List<SubscriptionFeatureModel>> GetAssignedFeaturesAsync(string id) =>
            dBContext.SubscriptionFeature
                .Where(a => a.SubscriptionPlanId == id && a.RecordStatus == RecordStatusConstant.Active)
                .OrderBy(a => a.Category).ThenBy(a => a.Feature)
                .ToListAsync();

        private async Task SaveWithConcurrencyCheckAsync()
        {
            try
            {
                await dBContext.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new KnownException(ErrorMessageConstant.ItemAlreadyChanged);
            }
        }
    }
}