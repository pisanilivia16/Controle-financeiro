namespace ProjetoInicio.Services;

public interface ISenhaService
{
    /// <summary>Gera o hash da senha (com salt) para guardar no banco.</summary>
    string Hash(string senha);

    /// <summary>Confere se a senha digitada corresponde ao hash guardado.</summary>
    bool Verificar(string senha, string hashSalvo);
}
