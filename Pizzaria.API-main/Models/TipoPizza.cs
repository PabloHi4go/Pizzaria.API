namespace Pizzaria.API.Models;

public class TipoPizza
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public float CalculoValor { get; set; }
}