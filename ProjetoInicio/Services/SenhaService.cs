using System.Security.Cryptography;

namespace ProjetoInicio.Services;

// ============================================================================
// TEMPORÁRIO: usa PBKDF2 só para o sistema funcionar enquanto o Argon2 não entra.
// VITÓRIA: trocar o corpo de Hash() e Verificar() por Argon2 (o trabalho exige Argon2).
// Só mexer neste arquivo: o resto do sistema usa apenas a interface ISenhaService.
// ============================================================================
public class SenhaService : ISenhaService
{
    public string Hash(string senha)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(senha, salt, 100_000, HashAlgorithmName.SHA256, 32);
        return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public bool Verificar(string senha, string hashSalvo)
    {
        var partes = hashSalvo.Split('.');
        if (partes.Length != 2) return false;

        var salt = Convert.FromBase64String(partes[0]);
        var esperado = Convert.FromBase64String(partes[1]);
        var calculado = Rfc2898DeriveBytes.Pbkdf2(senha, salt, 100_000, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(calculado, esperado);
    }
}
