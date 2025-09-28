namespace Infrastructure.Authentication.Google;

internal sealed class GoogleOAuthOptions
{
    public const string SectionName = "GoogleOAuth";
    
    public string ClientId { get; set; } = string.Empty;
    
    public int ClockSkewSeconds { get; set; } = 120;
}