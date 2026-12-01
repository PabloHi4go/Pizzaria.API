namespace Pizzaria.API.DTOs;


public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiraEm { get; set; }
    public string Usuario { get; set; } = string.Empty;
    public string Papel { get; set; } = "Admin";
}