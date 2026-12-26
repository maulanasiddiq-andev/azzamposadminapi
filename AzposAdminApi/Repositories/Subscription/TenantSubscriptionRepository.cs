using AutoMapper;
using AzposAdminApi.Constants;
using AzposAdminApi.Dtos.Subscription;
using AzposAdminApi.Exceptions;
using AzposAdminApi.Extensions;
using AzposAdminApi.Helpers;
using AzposAdminApi.Models;
using AzposAdminApi.Models.Masterdata;
using AzposAdminApi.Models.Subscription;
using AzposAdminApi.Repositories.Masterdata;

namespace AzposAdminApi.Repositories.Subscription
{
    public class TenantSubscriptionRepository
    {
        private readonly TenantRepository tenantRepository;
        private readonly string tableName = "TenantSubscription";
        private readonly ActionModelHelper actionModelHelper;
        private readonly AzposAdminDBContext adminDBContext;
        private readonly AzPosDBContext dBContext;

        public TenantSubscriptionRepository(
            TenantRepository tenantRepository,
            AzposAdminDBContext adminDBContext,
            AzPosDBContext dBContext
        )
        {
            this.tenantRepository = tenantRepository;
            this.adminDBContext = adminDBContext;
            this.dBContext = dBContext;

            actionModelHelper = new ActionModelHelper();
        }

        public async Task<TenantSubscriptionModel> CreateTenantWithSubscriptionAsync(TenantSubscriptionRegisterDto tenantSubscription)
        {
            // create tenant
            var newTenant = new TenantModel()
            {
                Nama = tenantSubscription.Nama,
                Alamat = tenantSubscription.Alamat,
                Email = tenantSubscription.Email,
                HeaderLaporan = tenantSubscription.HeaderLaporan,
                Kode = "",
                KontakPerson = tenantSubscription.KontakPerson,
                Telepon = tenantSubscription.Telepon,
                NPWP = tenantSubscription.NPWP,
                Logo = tenantSubscription.Logo,
                Deskripsi = "",
                RecordStatus = RecordStatusConstant.Active,
                FullDomain = tenantSubscription.FullDomain,
                SubDomain = tenantSubscription.SubDomain,
                JoinDate = tenantSubscription.JoinDate,
                NoHP = tenantSubscription.NoHP,
                NoWA = tenantSubscription.NoWA,
                NoRekening = tenantSubscription.NoRekening,
                UseSalesChannel = false,
                UseProsesStokOpname = false,
                UseBisaDikirim = false,
                TelegramBotId = "",
                TelegramChatId = "",
                UserTelegram = tenantSubscription.UserTelegram,
                IsUseShipdeo = false,
                Timezone = tenantSubscription.Timezone,
                FooterPrintKasir = "",
                IsShowLogoHeaderPrintKasir = false,
                IsShowLogoHeaderPrintLaporan = false,
                IsShowNoHpInvoice = false,
                IsShowNoWaInvoice = false,
                CreatedBy = "Registration",
                ModifiedBy = "Registration"
            };

            TenantModel? tenant = await RegisterTenant(newTenant);

            // assign subscription
            var newTenantSubscription = new TenantSubscriptionModel()
            {
                TenantId = tenant?.TenantId ?? "",
                SubscriptionPlanId = tenantSubscription.SubscriptionPlanId,
                MasaAktif = tenantSubscription.MasaAktif,
                ActiveFromDate = DateTime.UtcNow,
                ActiveUntilDate = DateTime.UtcNow.AddDays(tenantSubscription.MasaAktif)
            };

            actionModelHelper.AssignCreateModel(newTenantSubscription, tableName, tenant?.TenantId ?? "", null);

            await CreateAsync(newTenantSubscription);

            return newTenantSubscription;
        }

        public async Task CreateAsync(TenantSubscriptionModel tenantSubscription)
        {
            adminDBContext.Add(tenantSubscription);
            await adminDBContext.SaveChangesAsync();
        }

        // return a TenantModel for assigning the ID to TenantSubscriptionModel
        public async Task<TenantModel?> RegisterTenant(TenantModel tenant)
        {
            if (tenant is null)
            {
                throw new KnownException(ErrorMessageConstant.ItemNotFound.ReplaceData("Tenant"));
            }

            if (tenant is null)
            {
                throw new KnownException(ErrorMessageConstant.ItemNotFound.ReplaceData("Tenant"));
            }

            // using var transaction = dBContext.Database.BeginTransaction();
            try
            {
                await using (var transaction = await adminDBContext.Database.BeginTransactionAsync())
                {
                    string createdBy = "Registration";

                    actionModelHelper.AssignCreateModel(tenant, "Tenant", createdBy, null);

                    TenantConfigModel tenantConfig = new TenantConfigModel()
                    {
                        TenantId = tenant.TenantId,
                        UkuranKertasAlamatPengiriman = UkuranKertasPrintContant.A4,
                        UkuranKertasPesananPenjualan = UkuranKertasPrintContant.A4,
                        UkuranKertasLabelPengiriman = UkuranKertasPrintContant.A4,
                        UkuranKertasInvoicePenjualan = UkuranKertasPrintContant.A4,
                        RecordStatus = RecordStatusConstant.Active,
                        Deskripsi = "Default"
                    };

                    actionModelHelper.AssignCreateModel(tenantConfig, "TenantConfig", createdBy, null);

                    tenant.Kode = await tenantRepository.GenerateKodeTenant();
                    dBContext.Add(tenant);
                    dBContext.Add(tenantConfig);
                    await dBContext.SaveChangesAsync();

                    // Add Akun
                    DateTime dateNow = DateTime.UtcNow;
                    // var listPajak = await pajakRepository.FindAllActiveAsync();

                    // int totalItem = 0;
                    // foreach (var item in listPajak)
                    // {
                    //     item.OldId = item.PajakId;
                    //     item.Kode = $"{PrefixKodeConstant.Pajak}{dateNow:MM}{dateNow:yy}{totalItem}";
                    //     item.PajakId = Guid.NewGuid().ToString("N");

                    //     totalItem++;
                    // }

                    // var listAkun = await akunRepository.FindAllActiveAsync(tenant.TenantId);
                    // var listMappingAkun = await mappingAkunRepository.FindAllActiveAsync(tenant.TenantId);

                    // listAkun = listAkun.OrderBy(a => a.NomorAkun).ToList();

                    // foreach (var item in listAkun)
                    // {
                    //     string newId = Guid.NewGuid().ToString("N");
                    //     item.Saldo = 0;
                    //     item.PajakId = listPajak.FirstOrDefault(a => a.OldId == item.PajakId)?.PajakId ?? "";
                    //     item.OldId = item.AkunId;
                    //     item.AkunId = newId;
                    //     item.CoaId = item.CoaId;
                    // }

                    // foreach (var item in listAkun)
                    // {
                    //     item.ChildOfAkunId = listAkun.FirstOrDefault(a => a.OldId == item.ChildOfAkunId)?.AkunId ?? "";
                    // }

                    // totalItem = 0;
                    // foreach (var item in listMappingAkun)
                    // {
                    //     string newId = Guid.NewGuid().ToString("N");

                    //     item.Kode = $"{PrefixKodeConstant.MappingAkun}{dateNow:MM}{dateNow:yy}{totalItem}";
                    //     item.MappingAkunId = newId;
                    //     item.AkunId = listAkun.FirstOrDefault(a => a.OldId == item.AkunId)?.AkunId ?? "";

                    //     totalItem++;
                    // }

                    // foreach (var pajak in listPajak)
                    // {
                    //     var newPajak = imapper.Map<PajakModel>(pajak);
                    //     actionModelHelper.AssignCreateWithExistingId(newPajak, "Pajak", pajak.PajakId, tenant.CreatedBy, tenant.TenantId);

                    //     dBContext.Add(newPajak);
                    //     await dBContext.SaveChangesAsync();
                    // }

                    // foreach (var akun in listAkun)
                    // {
                    //     var newAkun = imapper.Map<AkunModel>(akun);
                    //     actionModelHelper.AssignCreateWithExistingId(newAkun, "Akun", akun.AkunId, tenant.CreatedBy, tenant.TenantId);

                    //     dBContext.Add(newAkun);
                    //     await dBContext.SaveChangesAsync();
                    // }

                    // foreach (var mapping in listMappingAkun)
                    // {
                    //     var newMapping = imapper.Map<MappingAkunModel>(mapping);
                    //     actionModelHelper.AssignCreateWithExistingId(newMapping, "MappingAkun", mapping.MappingAkunId, tenant.CreatedBy, tenant.TenantId);

                    //     dBContext.Add(newMapping);
                    //     await dBContext.SaveChangesAsync();
                    // }

                    // Add Admin
                    DefaultGeneratorHelper generatorHelper = new(tenant.CreatedBy, tenant.TenantId, dBContext);
                    var adminUsers = await generatorHelper.GenerateFirstAdminWithReturn(tenant.Nama);

                    await adminDBContext.SaveChangesAsync();
                    await transaction.CommitAsync();
                }

                await tenantRepository.GenerateDefaultData(tenant, tenant.TenantId);

                return tenant;
            }
            catch (KnownException)
            {
                // await transaction.RollbackAsync();

                throw;
            }
            catch (Exception)
            {
                // await transaction.RollbackAsync();

                // activityLogService.SaveErrorLog(ex, "Create Tenant", userId, tenantId);
                throw;
            }
        }
    }
}

