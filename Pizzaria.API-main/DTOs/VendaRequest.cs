namespace Pizzaria.API.DTOs;

public class VendaRequest
{
    public int UsuarioId { get; set; }
    public int PizzaId { get; set; }
    public int? PizzaId2 { get; set; }
    public int Quantidade { get; set; }
    public decimal ValorTotal { get; set; }
    public int? Borda { get; set; }
    public int? TipoDaPizza { get; set; }
    public int? StatusId { get; set; }
    public int? AcompanhamentoId { get; set; }
    // Itens extras (tabela VendaAcompanhamentos)
    public List<ItemAcompanhamentoRequest>? Acompanhamentos { get; set; }
}

public class ItemAcompanhamentoRequest
{
    public int AcompanhamentoID { get; set; }
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
}