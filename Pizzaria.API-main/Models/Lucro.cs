namespace Pizzaria.API.Models;

public class Lucro
{
    public int VendaID { get; set; }
    public decimal CustoTotal { get; set; }
    public decimal VendasValorTotal { get; set; }
    public decimal LucroValor { get; set; }
}