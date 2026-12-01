using MySqlConnector;
using Pizzaria.API.Models;

namespace Pizzaria.API.Repositories;

public class StatusRepository
{
    private readonly string _cs;
    public StatusRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

    private async Task<MySqlConnection> ConnAsync()
    {
        var c = new MySqlConnection(_cs);
        await c.OpenAsync();
        return c;
    }

    public async Task<List<Status>> GetAllAsync()
    {
        var list = new List<Status>();
        using var conn = await ConnAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT StatusId, Nome, Cor FROM Status ORDER BY StatusId";
        using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(new Status { StatusId = r.GetInt32(0), Nome = r.GetString(1), Cor = r.GetString(2) });
        return list;
    }

    public async Task<Status> CreateAsync(Status s)
    {
        using var conn = await ConnAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO Status (Nome, Cor) VALUES (@Nome, @Cor)";
        cmd.Parameters.AddWithValue("@Nome", s.Nome);
        cmd.Parameters.AddWithValue("@Cor", s.Cor);
        await cmd.ExecuteNonQueryAsync();
        s.StatusId = (int)cmd.LastInsertedId;
        return s;
    }

    public async Task<bool> UpdateAsync(Status s)
    {
        using var conn = await ConnAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Status SET Nome=@Nome, Cor=@Cor WHERE StatusId=@Id";
        cmd.Parameters.AddWithValue("@Id", s.StatusId);
        cmd.Parameters.AddWithValue("@Nome", s.Nome);
        cmd.Parameters.AddWithValue("@Cor", s.Cor);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var conn = await ConnAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Status WHERE StatusId=@Id";
        cmd.Parameters.AddWithValue("@Id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}