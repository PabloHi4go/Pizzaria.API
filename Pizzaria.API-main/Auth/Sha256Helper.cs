using System.Security.Cryptography;
using System.Text;

namespace Pizzaria.API.Auth;

public static class Sha256Helper
{
    /// <summary>
    /// Gera SHA-256 em hexadecimal minúsculo (64 chars) — compatível com Admins.SenhaHash char(64).
    /// </summary>
    public static string Hash(string senha)
    {
        var bytes = Encoding.UTF8.GetBytes(senha);
        var hash = SHA256.HashData(bytes);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    public static bool Verificar(string senha, string hashArmazenado)
    {
        var calculado = Hash(senha);
        return CryptographicOperations.FixedTimeEquals(
            Encoding.ASCII.GetBytes(calculado),
            Encoding.ASCII.GetBytes(hashArmazenado.ToLowerInvariant()));
    }
}