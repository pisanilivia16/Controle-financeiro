using System.ComponentModel.DataAnnotations;

namespace ProjetoInicio.Models;

public class Categoria
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome da categoria.")]
    [StringLength(60)]
    public string Nome { get; set; } = string.Empty;

    [Display(Name = "Tipo")]
    public TipoLancamento Tipo { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public ICollection<Lancamento> Lancamentos { get; set; } = new List<Lancamento>();
}
