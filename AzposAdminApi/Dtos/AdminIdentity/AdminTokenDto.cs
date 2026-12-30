namespace AzposAdminApi.Dtos.AdminIdentity
{
    public class AdminTokenDto
    {
        public string Token { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime? RefreshTokenExpiryTime { get; set; }
        public bool NeedTelegramToLogin { get; set; }
        public bool IsValidLogin { get; set; }
    }
}