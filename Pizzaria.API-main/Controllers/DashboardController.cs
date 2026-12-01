using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pizzaria.API.DTOs;
using Pizzaria.API.Repositories;

namespace Pizzaria.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class DashboardController : ControllerBase
{
    private readonly DashboardRepository _repo;
    public DashboardController(DashboardRepository repo) => _repo = repo;

    /// <summary>Resumo do negócio: receita, custo, lucro, pedidos, clientes.</summary>
    [HttpGet("resumo")]
    public async Task<ActionResult<DashboardResumo>> Resumo() =>
        Ok(await _repo.GetResumoAsync());

    /// <summary>Vendas agrupadas por dia nos últimos N dias (padrão 30).</summary>
    [HttpGet("vendas-por-dia")]
    public async Task<ActionResult<List<VendaPorDia>>> VendasPorDia([FromQuery] int dias = 30)
    {
        if (dias < 1 || dias > 365) return BadRequest(new { mensagem = "dias deve estar entre 1 e 365." });
        return Ok(await _repo.GetVendasPorDiaAsync(dias));
    }

    /// <summary>Pizzas mais vendidas.</summary>
    [HttpGet("top-pizzas")]
    public async Task<ActionResult<List<PizzaMaisVendida>>> TopPizzas([FromQuery] int top = 10) =>
        Ok(await _repo.GetTopPizzasAsync(top));

    /// <summary>Clientes que mais gastaram.</summary>
    [HttpGet("top-clientes")]
    public async Task<ActionResult<List<TopCliente>>> TopClientes([FromQuery] int top = 10) =>
        Ok(await _repo.GetTopClientesAsync(top));

    /// <summary>Pedidos agrupados por status (para gráfico de pizza/donut).</summary>
    [HttpGet("pedidos-por-status")]
    public async Task<ActionResult<List<PedidoPorStatus>>> PedidosPorStatus() =>
        Ok(await _repo.GetPedidosPorStatusAsync());
}