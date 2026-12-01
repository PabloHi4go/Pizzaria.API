// Adicione este método ao UsuariosController (não remove os existentes)
[HttpGet("com-estatisticas")]
public async Task<IActionResult> ComEstatisticas()
{
    using var conn = new MySqlConnector.MySqlConnection(
        HttpContext.RequestServices.GetRequiredService<IConfiguration>()
            .GetConnectionString("DefaultConnection"));
    await conn.OpenAsync();
    using var cmd = conn.CreateCommand();
    cmd.CommandText = @"
        SELECT u.Id, u.Nome, u.Email, u.Telefone,
               COUNT(v.Id) AS Pedidos,
               COALESCE(SUM(v.ValorTotal),0) AS Gasto
        FROM Usuarios u
        LEFT JOIN Vendas v ON v.UsuarioId = u.Id
        GROUP BY u.Id, u.Nome, u.Email, u.Telefone
        ORDER BY Gasto DESC";
    using var r = await cmd.ExecuteReaderAsync();
    var list = new List<object>();
    while (await r.ReadAsync())
        list.Add(new
        {
            id = r.GetInt32(0),
            nome = r.GetString(1),
            email = r.GetString(2),
            telefone = r.GetString(3),
            pedidos = r.GetInt32(4),
            totalGasto = r.GetDecimal(5)
        });
    return Ok(list);
}