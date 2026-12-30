using System.ComponentModel.DataAnnotations;

namespace AzposAdminApi.Models.Adminidentity
{
    public class AdminTokenModel
    {
        [Key]
        public string AdminTokenId { get; set; } = string.Empty;

        [Required]
        public string AdminId { get; set; } = string.Empty;

        [Required]
        public string Token { get; set; } = string.Empty;

        public string? UrlToken { get; set; }

        public DateTime ExiredToken { get; set; }

        /// <summary>
        /// Browser and version
        /// </summary>
        public string? Browser { get; set; }

        public string? Device { get; set; }

        /// <summary>
        /// OS dan Version
        /// </summary>
        public string? OsVersion { get; set; }

        public string? UserAgent { get; set; }

        public string? Location { get; set; }

        public double? LocationLatitude { get; set; }

        public double? LocationLongitude { get; set; }
    }
}