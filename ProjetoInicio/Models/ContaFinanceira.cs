using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetoInicio.Models;

public class ContaFinanceira
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome da conta.")]
    [StringLength(60)]
    public string Nome { get; set; } = string.Empty;

    [Display(Name = "Tipo")]
    public TipoConta Tipo { get; set; }

    [Display(Name = "Saldo inicial")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal SaldoInicial { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public ICollection<Lancamento> Lancamentos { get; set; } = new List<Lancamento>();

    // Calculado no controller (saldo inicial + receitas - despesas). Não vai para o banco.
    [NotMapped]
    public decimal SaldoAtual { get; set; }
}
