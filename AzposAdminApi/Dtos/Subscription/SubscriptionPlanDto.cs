using FluentValidation;

namespace AzposAdminApi.Dtos.Subscription
{
    public class SubscriptionPlanDto : BaseDto
    {
        public string SubscriptionPlanId { get; set; } = string.Empty;
        public string Nama { get; set; } = string.Empty;
        public int Harga { get; set; }
        public int MasaAktif { get; set; }
        public bool IsTrial { get; set; }
        public List<SubscriptionFeatureDto> Features { get; set; } = new();
    }

    public class SubscriptionPlanAddValidator : AbstractValidator<SubscriptionPlanDto>
    {
        public SubscriptionPlanAddValidator()
        {
            RuleFor(x => x.Nama)
                .NotEmpty().WithMessage("Nama Tidak Boleh Kosong");

            // Not a trial: Harga must be greater than 0
            RuleFor(x => x.Harga)
                .GreaterThan(0).WithMessage("Harga Harus Lebih Besar Dari 0")
                .When(x => !x.IsTrial);

            // Trial: Harga can be 0 (but not negative)
            RuleFor(x => x.Harga)
                .GreaterThanOrEqualTo(0).WithMessage("Harga Tidak Boleh Negatif")
                .When(x => x.IsTrial);

            RuleFor(x => x.MasaAktif)
                .GreaterThan(0).WithMessage("Masa Aktif Harus Lebih Besar Dari 0");
        }
    }
}