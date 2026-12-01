using MySqlConnector;
using Pizzaria.API.DTOs;
using Pizzaria.API.Models;

namespace Pizzaria.API.Repositories;

public class VendaRepository
{
    private readonly string _connectionString;
    public VendaRepository(IConfiguration configuration) =>
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;

    private async Task<MySqlConnection> CreateConnectionAsync()
    {
        var conn = new MySqlConnection(_connectionString);
        await conn.OpenAsync();
        return conn;
    }

    private const string BaseSelect = @"
        SELECT v.Id, v.UsuarioId, v.PizzaId, v.PizzaId2, v.Quantidade,
               v.CustoTotal, v.ValorTotal, v.DataVenda,
               v.borda, v.tipo_da_pizza, v.StatusId, v.AcompanhamentoId,
               u.Nome AS NomeUsuario,
               p1.Nome AS NomePizza,
               p2.Nome AS NomePizza2,
               bp.Nome AS NomeBorda,
               tp.Nome AS NomeTipoPizza,
               st.Nome AS NomeStatus, st.Cor AS CorStatus,
               ac.Nome AS NomeAcompanhamento
        FROM Vendas v
        INNER JOIN Usuarios u    ON u.Id = v.UsuarioId
        INNER JOIN Pizzas p1     ON p1.Id = v.PizzaId
        LEFT JOIN Pizzas p2      ON p2.Id = v.PizzaId2
        LEFT JOIN Borda_Pizza bp ON bp.ID = v.borda
        LEFT JOIN Tipo_pizza tp  ON tp.Id = v.tipo_da_pizza
        LEFT JOIN Status st      ON st.StatusId = v.StatusId
        LEFT JOIN Acompanhamentos ac ON ac.ID = v.AcompanhamentoId
    ";

    public async Task<List<Venda>> GetAllAsync()
    {
        var list = new List<Venda>();
        using var conn = await CreateConnectionAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = BaseSelect + " ORDER BY v.DataVenda DESC";
        using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) list.Add(Map(r));
        return list;
    }

    public async Task<Venda?> GetByIdAsync(int id)
    {
        using var conn = await CreateConnectionAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = BaseSelect + " WHERE v.Id = @Id";
        cmd.Parameters.AddWithValue("@Id", id);
        using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Map(r) : null;
    }

    public async Task<Venda> CreateAsync(VendaRequest req)
    {
        // Busca custo da pizza para preencher CustoTotal (Lucros dependem disso)
        decimal custoPizza;
        using (var c = await CreateConnectionAsync())
        using (var cmd = c.CreateCommand())
        {
            cmd.CommandText = "SELECT Custo FROM Pizzas WHERE Id=@Id";
            cmd.Parameters.AddWithValue("@Id", req.PizzaId);
            var obj = await cmd.ExecuteScalarAsync();
            custoPizza = obj == null || obj == DBNull.Value ? 0m : Convert.ToDecimal(obj);
        }

        var custoTotal = custoPizza * req.Quantidade;
        var dataVenda = DateTime.Now;

        using var conn = await CreateConnectionAsync();
        using var tx = await conn.BeginTransactionAsync();

        int vendaId;
        using (var cmd = conn.CreateCommand())
        {
            cmd.Transaction = tx;
            cmd.CommandText = @"
                INSERT INTO Vendas
                  (UsuarioId, PizzaId, PizzaId2, Quantidade, CustoTotal, ValorTotal,
                   DataVenda, borda, tipo_da_pizza, StatusId, AcompanhamentoId)
                VALUES
                  (@UsuarioId, @PizzaId, @PizzaId2, @Qtd, @CustoTotal, @ValorTotal,
                   @DataVenda, @Borda, @Tipo, @Status, @Acomp)";
            cmd.Parameters.AddWithValue("@UsuarioId", req.UsuarioId);
            cmd.Parameters.AddWithValue("@PizzaId", req.PizzaId);
            cmd.Parameters.AddWithValue("@PizzaId2", (object?)req.PizzaId2 ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Qtd", req.Quantidade);
            cmd.Parameters.AddWithValue("@CustoTotal", custoTotal);
            cmd.Parameters.AddWithValue("@ValorTotal", req.ValorTotal);
            cmd.Parameters.AddWithValue("@DataVenda", dataVenda);
            cmd.Parameters.AddWithValue("@Borda", (object?)req.Borda ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Tipo", (object?)req.TipoDaPizza ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Status", (object?)req.StatusId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Acomp", (object?)req.AcompanhamentoId ?? DBNull.Value);
            await cmd.ExecuteNonQueryAsync();
            vendaId = (int)cmd.LastInsertedId;
        }

        // Itens adicionais
        if (req.Acompanhamentos != null && req.Acompanhamentos.Count > 0)
        {
            foreach (var item in req.Acompanhamentos)
            {
                using var cmd = conn.CreateCommand();
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    INSERT INTO VendaAcompanhamentos (VendaID, AcompanhamentoID, Quantidade, PrecoUnitario)
                    VALUES (@VendaID, @AcompID, @Qtd, @PrecoUnit)";
                cmd.Parameters.AddWithValue("@VendaID", vendaId);
                cmd.Parameters.AddWithValue("@AcompID", item.AcompanhamentoID);
                cmd.Parameters.AddWithValue("@Qtd", item.Quantidade);
                cmd.Parameters.AddWithValue("@PrecoUnit", item.PrecoUnitario);
                await cmd.ExecuteNonQueryAsync();
            }
        }

        // Registra Lucros (1:1 com venda) — o schema permite, e mantém consistência.
        try
        {
            using var cmd = conn.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = @"
                INSERT INTO Lucros (VendaID, CustoTotal, VendasValorTotal, Lucro)
                VALUES (@VendaID, @Custo, @VendaValor, @Lucro)";
            cmd.Parameters.AddWithValue("@VendaID", vendaId);
            cmd.Parameters.AddWithValue("@Custo", custoTotal);
            cmd.Parameters.AddWithValue("@VendaValor", req.ValorTotal);
            cmd.Parameters.AddWithValue("@Lucro", req.ValorTotal - custoTotal);
            await cmd.ExecuteNonQueryAsync();
        }
        catch (MySqlException)
        {
            // Se Lucros já tem registro ou coluna não existe em algum ambiente,
            // ignoramos silenciosamente — dashboard calcula on-the-fly de qualquer forma.
        }

        await tx.CommitAsync();

        return (await GetByIdAsync(vendaId))!;
    }

    public async Task<bool> UpdateAsync(Venda venda)
    {
        using var conn = await CreateConnectionAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE Vendas
            SET UsuarioId=@UsuarioId, PizzaId=@PizzaId, PizzaId2=@PizzaId2,
                Quantidade=@Qtd, CustoTotal=@CustoTotal, ValorTotal=@ValorTotal,
                borda=@Borda, tipo_da_pizza=@Tipo, StatusId=@Status, AcompanhamentoId=@Acomp
            WHERE Id=@Id";
        cmd.Parameters.AddWithValue("@Id", venda.Id);
        cmd.Parameters.AddWithValue("@UsuarioId", venda.UsuarioId);
        cmd.Parameters.AddWithValue("@PizzaId", venda.PizzaId);
        cmd.Parameters.AddWithValue("@PizzaId2", (object?)venda.PizzaId2 ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Qtd", venda.Quantidade);
        cmd.Parameters.AddWithValue("@CustoTotal", venda.CustoTotal);
        cmd.Parameters.AddWithValue("@ValorTotal", venda.ValorTotal);
        cmd.Parameters.AddWithValue("@Borda", (object?)venda.Borda ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Tipo", (object?)venda.TipoDaPizza ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Status", (object?)venda.StatusId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Acomp", (object?)venda.AcompanhamentoId ?? DBNull.Value);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var conn = await CreateConnectionAsync();
        using var tx = await conn.BeginTransactionAsync();
        try
        {
            using (var c1 = conn.CreateCommand())
            {
                c1.Transaction = tx;
                c1.CommandText = "DELETE FROM VendaAcompanhamentos WHERE VendaID=@Id";
                c1.Parameters.AddWithValue("@Id", id);
                await c1.ExecuteNonQueryAsync();
            }
            using (var c2 = conn.CreateCommand())
            {
                c2.Transaction = tx;
                c2.CommandText = "DELETE FROM Lucros WHERE VendaID=@Id";
                c2.Parameters.AddWithValue("@Id", id);
                try { await c2.ExecuteNonQueryAsync(); } catch (MySqlException) { }
            }
            using (var c3 = conn.CreateCommand())
            {
                c3.Transaction = tx;
                c3.CommandText = "DELETE FROM Vendas WHERE Id=@Id";
                c3.Parameters.AddWithValue("@Id", id);
                var ok = await c3.ExecuteNonQueryAsync() > 0;
                await tx.CommitAsync();
                return ok;
            }
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    private static Venda Map(MySqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        UsuarioId = r.GetInt32(1),
        PizzaId = r.GetInt32(2),
        PizzaId2 = r.IsDBNull(3) ? null : r.GetInt32(3),
        Quantidade = r.GetInt32(4),
        CustoTotal = r.GetDecimal(5),
        ValorTotal = r.GetDecimal(6),
        DataVenda = r.GetDateTime(7),
        Borda = r.IsDBNull(8) ? null : r.GetInt32(8),
        TipoDaPizza = r.IsDBNull(9) ? null : r.GetInt32(9),
        StatusId = r.IsDBNull(10) ? null : r.GetInt32(10),
        AcompanhamentoId = r.IsDBNull(11) ? null : r.GetInt32(11),
        NomeUsuario = r.IsDBNull(12) ? null : r.GetString(12),
        NomePizza = r.IsDBNull(13) ? null : r.GetString(13),
        NomePizza2 = r.IsDBNull(14) ? null : r.GetString(14),
        NomeBorda = r.IsDBNull(15) ? null : r.GetString(15),
        NomeTipoPizza = r.IsDBNull(16) ? null : r.GetString(16),
        NomeStatus = r.IsDBNull(17) ? null : r.GetString(17),
        CorStatus = r.IsDBNull(18) ? null : r.GetString(18),
        NomeAcompanhamento = r.IsDBNull(19) ? null : r.GetString(19)
    };
}