using System.ComponentModel.DataAnnotations;

namespace AzposAdminApi.Models.Adminidentity
{
    public class AdminTokenLoginModel : BaseModel
    {
        public AdminTokenLoginModel()
        {
            ExpiredRefreshToken = DateTime.UtcNow;
        }

        [Key]
        public string AdminTokenLoginId { get; set; } = string.Empty;

        [Required]
        public string AdminId { get; set; } = string.Empty;

        [Required]
        public string Token { get; set; } = string.Empty;

        /// <summary>
        /// give url to user for login to system
        /// </summary>
        public string? UrlLoginToken { get; set; }

        public DateTime ExiredToken { get; set; }

        public bool IsAllowAccess { get; set; }

        public string? RefreshToken { get; set; }

        public DateTime? ExpiredRefreshToken { get; set; }

        /// <summary>
        /// Browser and version
        /// </summary>
        public string? Browser { get; set; }

        public string? Device { get; set; }

        /// <summary>
        /// OS dan Version
        /// </summary>
        public string? OsVersion { get; set; }

        public string? AdminAgent { get; set; }

        public string? Location { get; set; }

        public double? LocationLatitude { get; set; }

        public double? LocationLongitude { get; set; }
    }
}