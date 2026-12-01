using MySqlConnector;
using Pizzaria.API.Models;

namespace Pizzaria.API.Repositories;

public class TipoPizzaRepository
{
    private readonly string _cs;
    public TipoPizzaRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

    private async Task<MySqlConnection> ConnAsync()
    {
        var c = new MySqlConnection(_cs);
        await c.OpenAsync();
        return c;
    }

    public async Task<List<TipoPizza>> GetAllAsync()
    {
        var list = new List<TipoPizza>();
        using var conn = await ConnAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, Nome, Calculo_valor FROM Tipo_pizza ORDER BY Nome";
        using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(new TipoPizza { Id = r.GetInt32(0), Nome = r.GetString(1), CalculoValor = r.GetFloat(2) });
        return list;
    }

    public async Task<TipoPizza?> GetByIdAsync(int id)
    {
        using var conn = await ConnAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, Nome, Calculo_valor FROM Tipo_pizza WHERE Id=@Id";
        cmd.Parameters.AddWithValue("@Id", id);
        using var r = await cmd.ExecuteReaderAsync();
        if (await r.ReadAsync())
            return new TipoPizza { Id = r.GetInt32(0), Nome = r.GetString(1), CalculoValor = r.GetFloat(2) };
        return null;
    }

    public async Task<TipoPizza> CreateAsync(TipoPizza t)
    {
        using var conn = await ConnAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO Tipo_pizza (Nome, Calculo_valor) VALUES (@Nome, @Calc)";
        cmd.Parameters.AddWithValue("@Nome", t.Nome);
        cmd.Parameters.AddWithValue("@Calc", t.CalculoValor);
        await cmd.ExecuteNonQueryAsync();
        t.Id = (int)cmd.LastInsertedId;
        return t;
    }

    public async Task<bool> UpdateAsync(TipoPizza t)
    {
        using var conn = await ConnAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Tipo_pizza SET Nome=@Nome, Calculo_valor=@Calc WHERE Id=@Id";
        cmd.Parameters.AddWithValue("@Id", t.Id);
        cmd.Parameters.AddWithValue("@Nome", t.Nome);
        cmd.Parameters.AddWithValue("@Calc", t.CalculoValor);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var conn = await ConnAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Tipo_pizza WHERE Id=@Id";
        cmd.Parameters.AddWithValue("@Id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}