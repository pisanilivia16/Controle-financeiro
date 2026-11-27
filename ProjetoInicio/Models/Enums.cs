using System.ComponentModel.DataAnnotations;

namespace ProjetoInicio.Models;

public enum TipoConta
{
    Carteira,
    [Display(Name = "Conta corrente")] ContaCorrente,
    [Display(Name = "Poupança")] Poupanca,
    [Display(Name = "Cartão")] Cartao
}

public enum TipoLancamento
{
    Receita,
    Despesa
}
