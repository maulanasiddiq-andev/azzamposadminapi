using FluentValidation;

namespace AzposAdminApi.Dtos.Subscription
{
    public class TenantSubscriptionRegisterDto
    {
        public string Nama { get; set; } = string.Empty;

        public string SubDomain { get; set; } = string.Empty;

        public string FullDomain { get; set; } = string.Empty;

        public string? Alamat { get; set; }

        public string Telepon { get; set; } = string.Empty;

        public string NoHP { get; set; } = string.Empty;

        public string? NoWA { get; set; }

        public string? NoRekening { get; set; }

        public string? UserTelegram { get; set; }

        public string? KontakPerson { get; set; }

        public string? HeaderLaporan { get; set; }

        /// <summary>
        /// Image Base64 string
        /// </summary>
        /// <value></value>
        public string? Logo { get; set; }

        public string? NPWP { get; set; }

        public string? Email { get; set; }

        public DateTime JoinDate { get; set; }

        public string? Timezone { get; set; }

        public string? TimezoneName { get; set; }

        // Subscription
        public string SubscriptionPlanId { get; set; } = string.Empty;

        public int MasaAktif { get; set; }
    }

    public class TenantSubscriptionAddValidator : AbstractValidator<TenantSubscriptionRegisterDto>
    {
        public TenantSubscriptionAddValidator()
        {
            
        }
    }
}

