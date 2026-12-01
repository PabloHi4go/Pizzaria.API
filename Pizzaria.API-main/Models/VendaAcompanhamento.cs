namespace Pizzaria.API.Models;

public class VendaAcompanhamento
{
    public int ID { get; set; }
    public int VendaID { get; set; }
    public int AcompanhamentoID { get; set; }
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public string? NomeAcompanhamento { get; set; } // JOIN
}