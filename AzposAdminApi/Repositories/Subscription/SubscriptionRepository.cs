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
        private readonly ActionModelHelper actionModelHelper = new ActionModelHelper();
        private readonly string tableName = "SubscriptionPlan";
        private readonly IMapper imapper;
        public SubscriptionRepository(
            AzposAdminDBContext dBContext, 
            IMapper imapper
        )
        {
            this.dBContext = dBContext;
            this.imapper = imapper;
        }

        public async Task CreateAsync(SubscriptionPlanModel subscriptionPlan)
        {
            if (subscriptionPlan is null)
            {
                throw new KnownException(ErrorMessageConstant.ItemNotFound.ReplaceData("Subscription Plan"));
            }

            if (subscriptionPlan is null)
            {
                throw new KnownException(ErrorMessageConstant.ItemNotFound.ReplaceData("Subscription Plan"));
            }

            using var transaction = dBContext.Database.BeginTransaction();
            try
            {
                // string createdBy = userId ?? "Generator";
                string createdBy = "";

                actionModelHelper.AssignCreateModel(subscriptionPlan, tableName, createdBy, null);

                // subscriptionPlan.Kode = await GenerateKodeSubscriptionPlan();

                dBContext.Add(subscriptionPlan);
                await dBContext.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch (KnownException ex)
            {
                await transaction.RollbackAsync();

                throw new KnownException(ex.Message);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                // activityLogService.SaveErrorLog(ex, "Create SubscriptionPlan", userId, subscriptionPlanId);
                throw new Exception(ex.Message);
            }
        }

        public async Task<SearchSortPagingResponseDto> SearchSortFilterPagingAsync(SearchSortFilterPagingDto searchSortFilterPaging)
        {
            IQueryable<SubscriptionPlanModel> listSubscriptionPlanQuery = dBContext.SubscriptionPlan
                .AsQueryable();

            #region Filtering
            string? recordStatus = searchSortFilterPaging.RecordStatus;

            // if (string.IsNullOrEmpty(recordStatus))
            // {
            //     listSubscriptionPlanQuery = listSubscriptionPlanQuery.Where(a => a.RecordStatus.ToLower().Equals(RecordStatusConstant.Active.ToLower())).AsQueryable();
            // }
            // else if (recordStatus.ToLower() == RecordStatusConstant.ActiveInActive.ToLower())
            // {
            //     listSubscriptionPlanQuery = listSubscriptionPlanQuery
            //         .Where(a => a.RecordStatus.ToLower().Equals(RecordStatusConstant.Active.ToLower()) ||
            //     a.RecordStatus.ToLower().Equals(RecordStatusConstant.InActive.ToLower())).AsQueryable();
            // }
            // else if (recordStatus.ToLower() != RecordStatusConstant.All.ToLower())
            // {
            //     listSubscriptionPlanQuery = listSubscriptionPlanQuery.Where(a => a.RecordStatus.ToLower().Equals(recordStatus.ToLower())).AsQueryable();
            // }
            #endregion

            #region searching
            if (!string.IsNullOrEmpty(searchSortFilterPaging.Search))
            {
                string search = searchSortFilterPaging.Search.ToLower();

                listSubscriptionPlanQuery = listSubscriptionPlanQuery.Where(a => a.Nama.ToLower().Contains(search)).AsQueryable();
            }
            #endregion

            #region ordering

            string? sortBy = searchSortFilterPaging.SortBy;
            string? sortDir = searchSortFilterPaging.SortDir;

            // Set default ordering
            if (string.IsNullOrEmpty(sortDir))
                sortDir = "asc";

            if (string.IsNullOrEmpty(sortBy))
                sortBy = "nama";

            sortDir = sortDir.ToLower();
            sortBy = sortBy.ToLower();

            switch (sortBy)
            {
                case "nama":
                    if (sortDir == "asc")
                    {
                        listSubscriptionPlanQuery = listSubscriptionPlanQuery.OrderBy(a => a.Nama)
                            .ThenBy(a => a.SubscriptionPlanId).AsQueryable();
                    }
                    else
                    {
                        listSubscriptionPlanQuery = listSubscriptionPlanQuery.OrderByDescending(a => a.Nama)
                            .ThenBy(a => a.SubscriptionPlanId).AsQueryable();
                    }
                    break;
                case "deskripsi":
                    if (sortDir == "asc")
                    {
                        listSubscriptionPlanQuery = listSubscriptionPlanQuery.OrderBy(a => a.Deskripsi)
                            .ThenBy(a => a.SubscriptionPlanId).AsQueryable();
                    }
                    else
                    {
                        listSubscriptionPlanQuery = listSubscriptionPlanQuery.OrderByDescending(a => a.Deskripsi)
                            .ThenBy(a => a.SubscriptionPlanId).AsQueryable();
                    }
                    break;
                case "recordstatus":
                    if (sortDir == "asc")
                    {
                        listSubscriptionPlanQuery = listSubscriptionPlanQuery.OrderBy(a => a.RecordStatus)
                            .ThenBy(a => a.SubscriptionPlanId).AsQueryable();
                    }
                    else
                    {
                        listSubscriptionPlanQuery = listSubscriptionPlanQuery.OrderByDescending(a => a.RecordStatus)
                            .ThenBy(a => a.SubscriptionPlanId).AsQueryable();
                    }
                    break;
            }
            #endregion

            #region total item
            int totalItem = 0;
            if (searchSortFilterPaging.IsCount)
            {
                totalItem = await listSubscriptionPlanQuery.CountAsync();
            }

            #endregion

            #region mappingObject
            int skip = searchSortFilterPaging.PageIndex * searchSortFilterPaging.PageSize;
            int take = searchSortFilterPaging.PageSize;

            List<SubscriptionPlanModel> listSubscriptionPlan = await listSubscriptionPlanQuery.Skip(skip).Take(take).ToListAsync();

            List<SubscriptionPlanDto> listSubscriptionPlanDto = imapper.Map<List<SubscriptionPlanDto>>(listSubscriptionPlan);

            SearchSortPagingResponseDto objectResult = new()
            {
                Items = listSubscriptionPlanDto,
                TotalItem = totalItem,
                CurrentPage = searchSortFilterPaging.PageIndex,
                PageSize = searchSortFilterPaging.PageSize
            };

            #endregion

            return objectResult;
        }

        public async Task<SubscriptionPlanModel?> FindByIdAsync(string id)
        {
            SubscriptionPlanModel? role = await dBContext.SubscriptionPlan
                .SingleOrDefaultAsync(a => a.SubscriptionPlanId.Equals(id));

            return role;
        }

        public async Task<SubscriptionPlanWithFeatureDto> FindByIdWithAssignUnassignFeaturesAsync(string subscriptionPlanId)
        {
            SubscriptionPlanModel? subscriptionPlan = await dBContext.SubscriptionPlan
                                                .SingleOrDefaultAsync(a => a.SubscriptionPlanId.Equals(subscriptionPlanId));
            
            if (subscriptionPlan is null)
                throw new KnownException(ErrorMessageConstant.ItemNotFound.ReplaceData("Subscription Plan"));
            
            SubscriptionPlanWithFeatureDto subscriptionWithFeature = new()
            {
                SubscriptionPlanId = subscriptionPlan.SubscriptionPlanId,
                Nama = subscriptionPlan.Nama
            };

            List<SelectFeatureDto> subscriptionFeatures = await FindFeaturesAssignUnassignBySubscriptionPlanIdAsync(subscriptionPlanId);

            subscriptionWithFeature.Features = subscriptionFeatures;

            return subscriptionWithFeature;
        }

        public async Task<SubscriptionPlanDto?> FindByIdWithFeaturesAsync(string subscriptionPlanId)
        {
            SubscriptionPlanModel? subscriptionPlan = await dBContext.SubscriptionPlan
                .SingleOrDefaultAsync(a => a.SubscriptionPlanId.Equals(subscriptionPlanId));

            SubscriptionPlanDto subscriptionPlanDto = imapper.Map<SubscriptionPlanDto>(subscriptionPlan);

            List<SubscriptionFeatureModel> subscriptionFeatures = await GetSubscriptionFeatureBySubscriptionPlanIdAsync(subscriptionPlanId);

            subscriptionPlanDto.Features = imapper.Map<List<SubscriptionFeatureDto>>(subscriptionFeatures);

            return subscriptionPlanDto;
        }

        public async Task<List<SelectFeatureDto>> FindFeaturesAssignUnassignBySubscriptionPlanIdAsync(string subscriptionPlanId)
        {
            var features = FeatureMappingHelper.GetAllFeatures();

            List<SelectFeatureDto> selectFeatureDtos = new List<SelectFeatureDto>();

            List<SubscriptionFeatureModel> assignedFeatures = await GetSubscriptionFeatureBySubscriptionPlanIdAsync(subscriptionPlanId);

            if (features != null && features.Any())
            {
                foreach (var feature in features)
                {
                    SelectFeatureDto selectFeature = new SelectFeatureDto()
                    {
                        Category = feature.Category,
                        Name = feature.Name,
                        Feature = feature.Feature,
                        IsSelected = false
                    };

                    selectFeature.IsSelected = assignedFeatures.Exists(a => a.Name.Equals(feature.Name));

                    selectFeatureDtos.Add(selectFeature);
                }
            }

            selectFeatureDtos = selectFeatureDtos.OrderBy(a => a.Category).ThenBy(a => a.Feature).ToList();

            return selectFeatureDtos;
        }

        public async Task<List<SubscriptionFeatureModel>> GetSubscriptionFeatureBySubscriptionPlanIdAsync(string subscriptionPlanId)
        {
            List<SubscriptionFeatureModel> subscriptionFeatures = await dBContext.SubscriptionFeature
                .Where(a => a.SubscriptionPlanId.Equals(subscriptionPlanId) && a.RecordStatus.Equals(RecordStatusConstant.Active))
                .OrderBy(a => a.Category).ThenBy(a => a.Feature)
                .ToListAsync();

            return subscriptionFeatures;
        }

        public async Task UpdateRoleModulByListModuleAsync(SubscriptionPlanWithFeatureDto subscriptionPlanWithFeature)
        {
            if (subscriptionPlanWithFeature is null && subscriptionPlanWithFeature?.SubscriptionPlanId is null)
            {
                throw new KnownException(ErrorMessageConstant.MethodParameterNull);
            }

            // Remove existing role modul
            List<SubscriptionFeatureModel> SubscriptionFeatureToRemove = await GetSubscriptionFeatureBySubscriptionPlanIdAsync(subscriptionPlanWithFeature.SubscriptionPlanId);

            if (SubscriptionFeatureToRemove != null)
            {
                // Remove Features
                dBContext.RemoveRange(SubscriptionFeatureToRemove);
            }

            var selectedFeatures = subscriptionPlanWithFeature.Features.Where(a => a.IsSelected.Equals(true)).ToList();

            if (selectedFeatures.Count > 0)
            {
                // Add new selected role
                List<SubscriptionFeatureModel> featureToAdd = new List<SubscriptionFeatureModel>();
                foreach (SelectFeatureDto selectFeature in selectedFeatures)
                {
                    var subscriptionFeature = new SubscriptionFeatureModel
                    {
                        SubscriptionPlanId = subscriptionPlanWithFeature.SubscriptionPlanId,
                        SubscriptionPlanNama = subscriptionPlanWithFeature.Nama,
                        Category = selectFeature.Category,
                        Feature = selectFeature.Feature,
                        Name = selectFeature.Name,
                        RecordStatus = RecordStatusConstant.Active
                    };


                    actionModelHelper.AssignCreateModel(subscriptionFeature, "SubscriptionFeature", "Admin", "");

                    featureToAdd.Add(subscriptionFeature);
                }

                dBContext.AddRange(featureToAdd);
                await dBContext.SaveChangesAsync();
            }

            // //Remove Relate User from Memory
            // List<string> usersId = await dBContext.UserRole.AsNoTracking()
            //    .Where(a => a.TenantId.Equals(tenantId) && a.SubscriptionPlanId.Equals(subscriptionPlanWithFeature.SubscriptionPlanId))
            //    .Select(a => a.UserId).ToListAsync();

            // cacheService.RemoveUserRelatedCache(usersId);
        }

        public List<SubscriptionFeatureDto> GetAllFeatures()
        {
            var features = FeatureMappingHelper.GetAllFeatures();
            return features;
        }
    }
}