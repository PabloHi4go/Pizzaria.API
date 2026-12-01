namespace Pizzaria.API.Models;

public class Status
{
	public int StatusId { get; set; }
	public string Nome { get; set; } = string.Empty;
	public string Cor { get; set; } = "#000000"; // char(7) ex: #FF0000
}