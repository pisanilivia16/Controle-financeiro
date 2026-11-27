using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetoInicio.Models;

public class Lancamento
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe a descrição.")]
    [StringLength(120)]
    [Display(Name = "Descrição")]
    public string Descricao { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999", ParseLimitsInInvariantCulture = true, ErrorMessage = "O valor deve ser maior que zero.")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Valor { get; set; }

    [DataType(DataType.Date)]
    public DateTime Data { get; set; } = DateTime.Today;

    [Display(Name = "Tipo")]
    public TipoLancamento Tipo { get; set; }

    [Display(Name = "Conta")]
    public int ContaId { get; set; }
    public ContaFinanceira? Conta { get; set; }

    [Display(Name = "Categoria")]
    public int CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
}
