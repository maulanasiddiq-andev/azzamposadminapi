namespace AzposAdminApi.Settings
{
    public class JwtSettings
    {
        public string Key { get; set; } = string.Empty;

        public string Issuer { get; set; } = string.Empty;

        public string Audience { get; set; } = string.Empty;

        public int RefreshTokenExpirationInHour { get; set; }

        public int TokenExpirationInHour { get; set; }        
    }
}