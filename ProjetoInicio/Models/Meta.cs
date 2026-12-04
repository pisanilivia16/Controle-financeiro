using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetoInicio.Models;

public class Meta
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome da meta.")]
    [StringLength(80)]
    public string Nome { get; set; } = string.Empty;

    [Display(Name = "Valor alvo")]
    [Range(typeof(decimal), "0.01", "999999999", ParseLimitsInInvariantCulture = true, ErrorMessage = "O valor alvo deve ser maior que zero.")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal ValorAlvo { get; set; }

    [Display(Name = "Valor já guardado")]
    [Range(typeof(decimal), "0", "999999999", ParseLimitsInInvariantCulture = true, ErrorMessage = "O valor não pode ser negativo.")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal ValorAtual { get; set; }

    [DataType(DataType.Date)]
    public DateTime? Prazo { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    [NotMapped]
    public decimal Percentual => ValorAlvo > 0 ? Math.Min(100, ValorAtual / ValorAlvo * 100) : 0;
}
