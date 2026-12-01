using Microsoft.AspNetCore.Mvc;
using Pizzaria.API.Repositories;

namespace Pizzaria.API.Controllers;

[ApiController]
[Route("api/admin")]
public class AdminController : ControllerBase
{
    private readonly AdminRepository _repo;

    public AdminController(AdminRepository repo) => _repo = repo;

    /// <summary>
    /// Bootstrap do primeiro admin. Só funciona se a tabela Admins estiver vazia.
    /// Depois disso, use SQL direto para criar novos.
    /// </summary>
    [HttpPost("bootstrap")]
    public async Task<IActionResult> Bootstrap([FromBody] DTOs.LoginRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Usuario) || req.Senha.Length < 6)
            return BadRequest(new { mensagem = "Usuário obrigatório e senha com pelo menos 6 caracteres." });

        if (await _repo.BuscarPorUsuarioAsync(req.Usuario) != null)
            return Conflict(new { mensagem = "Já existe admin com esse usuário." });

        var admin = await _repo.CriarAsync(req.Usuario, req.Senha);
        return Ok(new { mensagem = "Admin criado.", id = admin.ID, usuario = admin.Usuario });
    }
}