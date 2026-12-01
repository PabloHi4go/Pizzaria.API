namespace Pizzaria.API.DTOs;

public class DashboardResumo
{
    public decimal TotalVendasValor { get; set; }
    public decimal TotalCusto { get; set; }
    public decimal TotalLucro { get; set; }
    public int TotalPedidos { get; set; }
    public int TotalClientes { get; set; }
    public int TotalPizzasAtivas { get; set; }
}

public class VendaPorDia
{
    public DateTime Dia { get; set; }
    public int Quantidade { get; set; }
    public decimal Valor { get; set; }
    public decimal Lucro { get; set; }
}

public class PizzaMaisVendida
{
    public int PizzaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int QuantidadeVendida { get; set; }
    public decimal Receita { get; set; }
    public decimal Custo { get; set; }
}

public class TopCliente
{
    public int UsuarioId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int Pedidos { get; set; }
    public decimal TotalGasto { get; set; }
}

public class PedidoPorStatus
{
    public int StatusId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cor { get; set; } = string.Empty;
    public int Quantidade { get; set; }
}