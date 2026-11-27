using System.ComponentModel.DataAnnotations;

namespace ProjetoInicio.Models;

public class Usuario
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    // Nunca guardar a senha em texto puro: aqui fica só o hash (Argon2)
    [Required, StringLength(500)]
    public string SenhaHash { get; set; } = string.Empty;

    public ICollection<ContaFinanceira> Contas { get; set; } = new List<ContaFinanceira>();
    public ICollection<Categoria> Categorias { get; set; } = new List<Categoria>();
}
