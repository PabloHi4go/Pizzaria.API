namespace Pizzaria.API.Auth;

public class JwtSettings
{
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "Pizzaria.API";
    public string Audience { get; set; } = "Pizzaria.Admin";
    public int ExpirationMinutes { get; set; } = 480; // 8h
}