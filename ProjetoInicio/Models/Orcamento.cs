using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetoInicio.Models;

// Limite mensal de gasto para uma categoria de despesa (vale para todos os meses)
public class Orcamento
{
    public int Id { get; set; }

    [Display(Name = "Categoria")]
    public int CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }

    [Display(Name = "Limite mensal")]
    [Range(typeof(decimal), "0.01", "999999999", ParseLimitsInInvariantCulture = true, ErrorMessage = "O limite deve ser maior que zero.")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Limite { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    // Calculados no controller para o mês exibido. Não vão para o banco.
    [NotMapped] public decimal Gasto { get; set; }
    [NotMapped] public decimal Restante => Limite - Gasto;
    [NotMapped] public decimal Percentual => Limite > 0 ? Gasto / Limite * 100 : 0;
}
