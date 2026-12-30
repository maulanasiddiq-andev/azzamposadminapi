using System.ComponentModel.DataAnnotations;

namespace AzposAdminApi.Models.Adminidentity
{
    public class AdminModel
    {
        [Key]
        public string AdminId { get; set; } = string.Empty;

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string HashPassword { get; set; } = string.Empty;

        public DateTime? LastAccessDate { get; set; }

        public bool? IsLocked { get; set; }

        public int? AccessFailedCount { get; set; }
    }
}