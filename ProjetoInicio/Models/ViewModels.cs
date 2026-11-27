using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProjetoInicio.Models;

// ----- Login / Cadastro -----
public class LoginViewModel
{
    [Required(ErrorMessage = "Informe o e-mail."), EmailAddress(ErrorMessage = "E-mail inválido.")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a senha."), DataType(DataType.Password)]
    public string Senha { get; set; } = string.Empty;
}

public class CadastroViewModel
{
    [Required(ErrorMessage = "Informe o nome."), StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o e-mail."), EmailAddress(ErrorMessage = "E-mail inválido."), StringLength(150)]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a senha.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "A senha deve ter pelo menos 8 caracteres.")]
    [DataType(DataType.Password)]
    public string Senha { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirme a senha.")]
    [Compare(nameof(Senha), ErrorMessage = "As senhas não conferem.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirmar senha")]
    public string ConfirmarSenha { get; set; } = string.Empty;
}

// ----- Dashboard -----
public class CategoriaTotal
{
    public string Nome { get; set; } = string.Empty;
    public decimal Total { get; set; }
}

public class DashboardViewModel
{
    public DateTime Mes { get; set; }
    public decimal TotalReceitas { get; set; }
    public decimal TotalDespesas { get; set; }
    public decimal Saldo => TotalReceitas - TotalDespesas;
    public List<CategoriaTotal> DespesasPorCategoria { get; set; } = new();
    public List<Lancamento> Ultimos { get; set; } = new();
}

// ----- Lista de lançamentos com filtros -----
public class LancamentosFiltroViewModel
{
    [DataType(DataType.Date)] public DateTime? De { get; set; }
    [DataType(DataType.Date)] public DateTime? Ate { get; set; }
    public TipoLancamento? Tipo { get; set; }
    public int? ContaId { get; set; }
    public int? CategoriaId { get; set; }

    public List<Lancamento> Lancamentos { get; set; } = new();
    public IEnumerable<SelectListItem> Contas { get; set; } = new List<SelectListItem>();
    public IEnumerable<SelectListItem> Categorias { get; set; } = new List<SelectListItem>();

    public decimal TotalReceitas { get; set; }
    public decimal TotalDespesas { get; set; }
}
