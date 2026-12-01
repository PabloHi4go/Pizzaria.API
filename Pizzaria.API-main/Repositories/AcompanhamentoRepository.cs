using MySqlConnector;
using Pizzaria.API.Models;

namespace Pizzaria.API.Repositories;

public class AcompanhamentoRepository
{
    private readonly string _cs;
    public AcompanhamentoRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

    private async Task<MySqlConnection> ConnAsync()
    {
        var c = new MySqlConnection(_cs);
        await c.OpenAsync();
        return c;
    }

    public async Task<List<Acompanhamento>> GetAllAsync()
    {
        var list = new List<Acompanhamento>();
        using var conn = await ConnAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT ID, Nome, Descricao, Preco, Categoria FROM Acompanhamentos ORDER BY Nome";
        using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(new Acompanhamento
            {
                ID = r.GetInt32(0),
                Nome = r.GetString(1),
                Descricao = r.GetString(2),
                Preco = r.GetDecimal(3),
                Categoria = r.GetString(4)
            });
        return list;
    }

    public async Task<Acompanhamento?> GetByIdAsync(int id)
    {
        using var conn = await ConnAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT ID, Nome, Descricao, Preco, Categoria FROM Acompanhamentos WHERE ID = @Id";
        cmd.Parameters.AddWithValue("@Id", id);
        using var r = await cmd.ExecuteReaderAsync();
        if (await r.ReadAsync())
            return new Acompanhamento
            {
                ID = r.GetInt32(0),
                Nome = r.GetString(1),
                Descricao = r.GetString(2),
                Preco = r.GetDecimal(3),
                Categoria = r.GetString(4)
            };
        return null;
    }

    public async Task<Acompanhamento> CreateAsync(Acompanhamento a)
    {
        using var conn = await ConnAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO Acompanhamentos (Nome, Descricao, Preco, Categoria)
                            VALUES (@Nome, @Descricao, @Preco, @Categoria)";
        cmd.Parameters.AddWithValue("@Nome", a.Nome);
        cmd.Parameters.AddWithValue("@Descricao", a.Descricao);
        cmd.Parameters.AddWithValue("@Preco", a.Preco);
        cmd.Parameters.AddWithValue("@Categoria", a.Categoria);
        await cmd.ExecuteNonQueryAsync();
        a.ID = (int)cmd.LastInsertedId;
        return a;
    }

    public async Task<bool> UpdateAsync(Acompanhamento a)
    {
        using var conn = await ConnAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"UPDATE Acompanhamentos
                            SET Nome=@Nome, Descricao=@Descricao, Preco=@Preco, Categoria=@Categoria
                            WHERE ID=@Id";
        cmd.Parameters.AddWithValue("@Id", a.ID);
        cmd.Parameters.AddWithValue("@Nome", a.Nome);
        cmd.Parameters.AddWithValue("@Descricao", a.Descricao);
        cmd.Parameters.AddWithValue("@Preco", a.Preco);
        cmd.Parameters.AddWithValue("@Categoria", a.Categoria);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var conn = await ConnAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Acompanhamentos WHERE ID=@Id";
        cmd.Parameters.AddWithValue("@Id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}