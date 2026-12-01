using MySqlConnector;
using Pizzaria.API.DTOs;

namespace Pizzaria.API.Repositories;

public class DashboardRepository
{
    private readonly string _cs;
    public DashboardRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

    private async Task<MySqlConnection> ConnAsync()
    {
        var c = new MySqlConnection(_cs);
        await c.OpenAsync();
        return c;
    }

    public async Task<DashboardResumo> GetResumoAsync()
    {
        using var conn = await ConnAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT
              COALESCE(SUM(ValorTotal), 0)   AS Receita,
              COALESCE(SUM(CustoTotal), 0)   AS Custo,
              COUNT(*)                       AS Pedidos
            FROM Vendas";

        using var r = await cmd.ExecuteReaderAsync();
        await r.ReadAsync();

        var resumo = new DashboardResumo
        {
            TotalVendasValor = r.GetDecimal(0),
            TotalCusto = r.GetDecimal(1),
            TotalLucro = r.GetDecimal(0) - r.GetDecimal(1),
            TotalPedidos = r.GetInt32(2)
        };
        await r.CloseAsync();

        using var c2 = conn.CreateCommand();
        c2.CommandText = "SELECT COUNT(*) FROM Usuarios";
        resumo.TotalClientes = Convert.ToInt32(await c2.ExecuteScalarAsync());

        using var c3 = conn.CreateCommand();
        c3.CommandText = "SELECT COUNT(*) FROM Pizzas WHERE Qtd > 0";
        resumo.TotalPizzasAtivas = Convert.ToInt32(await c3.ExecuteScalarAsync());

        return resumo;
    }

    public async Task<List<VendaPorDia>> GetVendasPorDiaAsync(int dias = 30)
    {
        var list = new List<VendaPorDia>();
        using var conn = await ConnAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT DATE(DataVenda) AS Dia,
                   COUNT(*) AS Qtd,
                   COALESCE(SUM(ValorTotal),0) AS Valor,
                   COALESCE(SUM(ValorTotal - CustoTotal),0) AS Lucro
            FROM Vendas
            WHERE DataVenda >= @Desde
            GROUP BY DATE(DataVenda)
            ORDER BY Dia";
        cmd.Parameters.AddWithValue("@Desde", DateTime.Today.AddDays(-dias));

        using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(new VendaPorDia
            {
                Dia = r.GetDateTime(0),
                Quantidade = r.GetInt32(1),
                Valor = r.GetDecimal(2),
                Lucro = r.GetDecimal(3)
            });
        return list;
    }

    public async Task<List<PizzaMaisVendida>> GetTopPizzasAsync(int top = 10)
    {
        var list = new List<PizzaMaisVendida>();
        using var conn = await ConnAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT p.Id, p.Nome,
                   SUM(v.Quantidade) AS Qtd,
                   SUM(v.ValorTotal) AS Receita,
                   SUM(v.CustoTotal) AS Custo
            FROM Vendas v
            INNER JOIN Pizzas p ON p.Id = v.PizzaId
            GROUP BY p.Id, p.Nome
            ORDER BY Qtd DESC
            LIMIT @Top";
        cmd.Parameters.AddWithValue("@Top", top);

        using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(new PizzaMaisVendida
            {
                PizzaId = r.GetInt32(0),
                Nome = r.GetString(1),
                QuantidadeVendida = Convert.ToInt32(r.GetDecimal(2)),
                Receita = r.GetDecimal(3),
                Custo = r.GetDecimal(4)
            });
        return list;
    }

    public async Task<List<TopCliente>> GetTopClientesAsync(int top = 10)
    {
        var list = new List<TopCliente>();
        using var conn = await ConnAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT u.Id, u.Nome, COUNT(*) AS Pedidos, SUM(v.ValorTotal) AS Gasto
            FROM Vendas v
            INNER JOIN Usuarios u ON u.Id = v.UsuarioId
            GROUP BY u.Id, u.Nome
            ORDER BY Gasto DESC
            LIMIT @Top";
        cmd.Parameters.AddWithValue("@Top", top);

        using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(new TopCliente
            {
                UsuarioId = r.GetInt32(0),
                Nome = r.GetString(1),
                Pedidos = r.GetInt32(2),
                TotalGasto = r.GetDecimal(3)
            });
        return list;
    }

    public async Task<List<PedidoPorStatus>> GetPedidosPorStatusAsync()
    {
        var list = new List<PedidoPorStatus>();
        using var conn = await ConnAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT st.StatusId, st.Nome, st.Cor, COUNT(v.Id) AS Qtd
            FROM Status st
            LEFT JOIN Vendas v ON v.StatusId = st.StatusId
            GROUP BY st.StatusId, st.Nome, st.Cor
            ORDER BY st.StatusId";
        using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(new PedidoPorStatus
            {
                StatusId = r.GetInt32(0),
                Nome = r.GetString(1),
                Cor = r.GetString(2),
                Quantidade = r.GetInt32(3)
            });
        return list;
    }
}