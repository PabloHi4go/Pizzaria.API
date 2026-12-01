namespace Pizzaria.API.Models;

public class Admin
{
    public int ID { get; set; }
    public string Usuario { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty; // SHA-256 hex (64 chars)
}