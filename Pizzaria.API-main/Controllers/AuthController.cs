using Microsoft.AspNetCore.Mvc;
using Pizzaria.API.Auth;
using Pizzaria.API.DTOs;
using Pizzaria.API.Repositories;

namespace Pizzaria.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AdminRepository _admins;
    private readonly TokenService _tokens;

    public AuthController(AdminRepository admins, TokenService tokens)
    {
        _admins = admins;
        _tokens = tokens;
    }

    /// <summary>Login exclusivo do dono/admin.</summary>
    [HttpPost("admin/login")]
    public async Task<ActionResult<LoginResponse>> LoginAdmin([FromBody] LoginRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Usuario) || string.IsNullOrWhiteSpace(req.Senha))
            return BadRequest(new { mensagem = "Usuário e senha são obrigatórios." });

        var admin = await _admins.BuscarPorUsuarioAsync(req.Usuario);
        if (admin == null || !Sha256Helper.Verificar(req.Senha, admin.SenhaHash))
            return Unauthorized(new { mensagem = "Credenciais inválidas." });

        var (token, expiraEm) = _tokens.GerarToken(admin);
        return Ok(new LoginResponse
        {
            Token = token,
            ExpiraEm = expiraEm,
            Usuario = admin.Usuario,
            Papel = "Admin"
        });
    }
}