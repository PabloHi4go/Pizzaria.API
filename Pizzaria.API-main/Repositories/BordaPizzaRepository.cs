using MySqlConnector;
using Pizzaria.API.Models;

namespace Pizzaria.API.Repositories;

public class BordaPizzaRepository
{
    private readonly string _cs;
    public BordaPizzaRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

    private async Task<MySqlConnection> ConnAsync()
    {
        var c = new MySqlConnection(_cs);
        await c.OpenAsync();
        return c;
    }

    public async Task<List<BordaPizza>> GetAllAsync()
    {
        var list = new List<BordaPizza>();
        using var conn = await ConnAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT ID, Nome, Valor FROM Borda_Pizza ORDER BY Nome";
        using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(new BordaPizza { ID = r.GetInt32(0), Nome = r.GetString(1), Valor = r.GetFloat(2) });
        return list;
    }

    public async Task<BordaPizza?> GetByIdAsync(int id)
    {
        using var conn = await ConnAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT ID, Nome, Valor FROM Borda_Pizza WHERE ID=@Id";
        cmd.Parameters.AddWithValue("@Id", id);
        using var r = await cmd.ExecuteReaderAsync();
        if (await r.ReadAsync())
            return new BordaPizza { ID = r.GetInt32(0), Nome = r.GetString(1), Valor = r.GetFloat(2) };
        return null;
    }

    public async Task<BordaPizza> CreateAsync(BordaPizza b)
    {
        using var conn = await ConnAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO Borda_Pizza (Nome, Valor) VALUES (@Nome, @Valor)";
        cmd.Parameters.AddWithValue("@Nome", b.Nome);
        cmd.Parameters.AddWithValue("@Valor", b.Valor);
        await cmd.ExecuteNonQueryAsync();
        b.ID = (int)cmd.LastInsertedId;
        return b;
    }

    public async Task<bool> UpdateAsync(BordaPizza b)
    {
        using var conn = await ConnAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Borda_Pizza SET Nome=@Nome, Valor=@Valor WHERE ID=@Id";
        cmd.Parameters.AddWithValue("@Id", b.ID);
        cmd.Parameters.AddWithValue("@Nome", b.Nome);
        cmd.Parameters.AddWithValue("@Valor", b.Valor);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var conn = await ConnAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Borda_Pizza WHERE ID=@Id";
        cmd.Parameters.AddWithValue("@Id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}