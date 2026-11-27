using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace ProjetoInicio.Helpers;

public static class EnumExtensions
{
    // Mostra o texto do [Display(Name = "...")] do enum (ex.: ContaCorrente -> "Conta corrente")
    public static string Nome(this Enum valor)
    {
        var membro = valor.GetType().GetMember(valor.ToString()).FirstOrDefault();
        var display = membro?.GetCustomAttribute<DisplayAttribute>();
        return display?.GetName() ?? valor.ToString();
    }
}
