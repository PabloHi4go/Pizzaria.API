using MySqlConnector;
using Pizzaria.API.Auth;
using Pizzaria.API.Models;

namespace Pizzaria.API.Repositories;

public class AdminRepository
{
    private readonly string _connectionString;

    public AdminRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    private async Task<MySqlConnection> CreateConnectionAsync()
    {
        var conn = new MySqlConnection(_connectionString);
        await conn.OpenAsync();
        return conn;
    }

    public async Task<Admin?> BuscarPorUsuarioAsync(string usuario)
    {
        using var connection = await CreateConnectionAsync();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT ID, Usuario, SenhaHash FROM Admins WHERE Usuario = @Usuario LIMIT 1";
        command.Parameters.AddWithValue("@Usuario", usuario);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Admin
            {
                ID = reader.GetInt32(0),
                Usuario = reader.GetString(1),
                SenhaHash = reader.GetString(2)
            };
        }
        return null;
    }

    /// <summary>
    /// Cria um admin. Uso pretendido: bootstrap via endpoint protegido por
    /// seed, ou executar manualmente em ferramenta SQL.
    /// </summary>
    public async Task<Admin> CriarAsync(string usuario, string senha)
    {
        using var connection = await CreateConnectionAsync();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Admins (Usuario, SenhaHash) VALUES (@Usuario, @SenhaHash)";
        command.Parameters.AddWithValue("@Usuario", usuario);
        command.Parameters.AddWithValue("@SenhaHash", Sha256Helper.Hash(senha));

        await command.ExecuteNonQueryAsync();

        return new Admin { ID = (int)command.LastInsertedId, Usuario = usuario };
    }
}