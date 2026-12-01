namespace Pizzaria.API.Models;

public class Venda
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public int PizzaId { get; set; }
    public int? PizzaId2 { get; set; }
    public int Quantidade { get; set; }
    public decimal CustoTotal { get; set; }
    public decimal ValorTotal { get; set; }
    public DateTime DataVenda { get; set; }
    public int? Borda { get; set; }
    public int? TipoDaPizza { get; set; }
    public int? StatusId { get; set; }
    public int? AcompanhamentoId { get; set; }

    // JOINs (somente leitura)
    public string? NomeUsuario { get; set; }
    public string? NomePizza { get; set; }
    public string? NomePizza2 { get; set; }
    public string? NomeBorda { get; set; }
    public string? NomeTipoPizza { get; set; }
    public string? NomeStatus { get; set; }
    public string? CorStatus { get; set; }
    public string? NomeAcompanhamento { get; set; }
}