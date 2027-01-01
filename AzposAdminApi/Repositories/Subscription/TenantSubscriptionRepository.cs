using System.Net;
using System.Text;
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
using AzposAdminApi.Services;

namespace AzposAdminApi.Repositories.Subscription
{
    public class TenantSubscriptionRepository
    {
        private readonly TenantRepository tenantRepository;
        private readonly string tableName = "TenantSubscription";
        private readonly ActionModelHelper actionModelHelper;
        private readonly AzposAdminDBContext adminDBContext;
        private readonly AzPosDBContext dBContext;
        private readonly EmailService emailService;

        public TenantSubscriptionRepository(
            TenantRepository tenantRepository,
            AzposAdminDBContext adminDBContext,
            AzPosDBContext dBContext,
            EmailService emailService
        )
        {
            this.tenantRepository = tenantRepository;
            this.adminDBContext = adminDBContext;
            this.dBContext = dBContext;
            this.emailService = emailService;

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
                ActiveUntilDate = DateTime.UtcNow.AddDays(tenantSubscription.MasaAktif),
                RecordStatus = RecordStatusConstant.Active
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

                    var emailBody = BuildEmailBody(tenant.Nama, adminUsers);

                    await emailService.SendEmailAsync(tenant.Email, "Pendaftaran Tenant di AzzamPOS berhasil", emailBody);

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

        public static string BuildEmailBody(string tenantName, IReadOnlyList<string> adminUsers)
        {
            var cards = new StringBuilder();

            for (var i = 0; i < adminUsers.Count; i++)
            {
                var user = WebUtility.HtmlEncode(adminUsers[i]);

                cards.Append($$"""
                    <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="margin-bottom:16px;background-color:#f8fafc;border:1px solid #e2e8f0;border-radius:12px;border-collapse:separate;">
                    <tr>
                        <td style="padding:20px 24px;">
                        <div style="font-size:12px;font-weight:bold;letter-spacing:1px;color:#4f46e5;text-transform:uppercase;margin-bottom:12px;">User {{i + 1}}</div>
                        <table role="presentation" cellpadding="0" cellspacing="0" border="0">
                            <tr>
                            <td style="padding:4px 16px 4px 0;font-size:14px;color:#64748b;">Username</td>
                            <td style="padding:4px 0;font-family:Consolas,'Courier New',monospace;font-size:15px;font-weight:bold;color:#0f172a;word-break:break-all;">{{user}}</td>
                            </tr>
                            <tr>
                            <td style="padding:4px 16px 4px 0;font-size:14px;color:#64748b;">Password</td>
                            <td style="padding:4px 0;font-family:Consolas,'Courier New',monospace;font-size:15px;font-weight:bold;color:#0f172a;word-break:break-all;">{{user}}</td>
                            </tr>
                        </table>
                        </td>
                    </tr>
                    </table>
                    """);
            }

            var tenant = WebUtility.HtmlEncode(tenantName);

            return $$"""
                <!DOCTYPE html>
                <html lang="id">
                <head>
                <meta charset="utf-8">
                <meta name="viewport" content="width=device-width, initial-scale=1.0">
                <title>Informasi Akun Admin</title>
                </head>
                <body style="margin:0;padding:0;background-color:#f1f5f9;font-family:'Segoe UI',Helvetica,Arial,sans-serif;">
                <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="background-color:#f1f5f9;">
                    <tr>
                    <td align="center" style="padding:32px 16px;">
                        <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="max-width:600px;background-color:#ffffff;border-radius:16px;overflow:hidden;">
                        <tr>
                            <td style="background-color:#4f46e5;padding:32px;text-align:center;">
                            <h1 style="margin:0;font-size:24px;color:#ffffff;">Selamat Datang!</h1>
                            <p style="margin:8px 0 0;font-size:14px;color:#e0e7ff;">Akun admin untuk {{tenant}} telah dibuat</p>
                            </td>
                        </tr>
                        <tr>
                            <td style="padding:32px;">
                            <p style="margin:0 0 16px;font-size:15px;line-height:1.6;color:#334155;">Halo,</p>
                            <p style="margin:0 0 24px;font-size:15px;line-height:1.6;color:#334155;">Terima kasih telah bergabung. Berikut informasi akun admin yang dapat Anda gunakan untuk masuk ke sistem:</p>
                            {{cards}}
                            <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="margin-top:8px;background-color:#fffbeb;">
                                <tr>
                                <td style="border-left:4px solid #f59e0b;padding:14px 16px;font-size:14px;line-height:1.6;color:#92400e;">
                                    <strong>Penting:</strong> Demi keamanan, segera ganti password Anda setelah login pertama dan jangan bagikan informasi ini kepada pihak yang tidak berkepentingan.
                                </td>
                                </tr>
                            </table>
                            <p style="margin:24px 0 0;font-size:15px;line-height:1.6;color:#334155;">Salam hangat,<br><strong>Tim Administrator</strong></p>
                            </td>
                        </tr>
                        <tr>
                            <td style="padding:20px 32px;background-color:#f8fafc;text-align:center;font-size:12px;color:#94a3b8;">
                            Email ini dikirim secara otomatis. Mohon untuk tidak membalas email ini.
                            </td>
                        </tr>
                        </table>
                    </td>
                    </tr>
                </table>
                </body>
                </html>
                """;
        }
    }
}

