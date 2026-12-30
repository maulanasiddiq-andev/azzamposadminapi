using System.ComponentModel.DataAnnotations;
using FluentValidation;

namespace AzposAdminApi.Dtos.AdminIdentity
{
    public class AdminLoginDto
    {
        [Required]
		public string Username { get; set; } = string.Empty;

		[Required]
		public string Password { get; set; } = string.Empty;
    }

    public class AdminLoginValidator: AbstractValidator<AdminLoginDto>
    {
        public AdminLoginValidator()
        {
            RuleFor(x => x.Username).NotEmpty().WithMessage("Username is required.");
            RuleFor(x => x.Password).NotEmpty().WithMessage("Password is required.");
        }
    }
}