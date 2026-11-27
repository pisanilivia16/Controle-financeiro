using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ProjetoInicio.Filters;

// Bloqueia o acesso por URL a quem não está logado.
// Contrato com a sessão: depois do login, a sessão guarda "UsuarioId" (int).
// VITÓRIA: pode melhorar aqui (ex.: guardar a URL de retorno, checar se o usuário ainda existe).
public class RequerLoginAttribute : Attribute, IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (context.HttpContext.Session.GetInt32("UsuarioId") == null)
        {
            context.Result = new RedirectToActionResult("Login", "Account", null);
        }
    }

    public void OnActionExecuted(ActionExecutedContext context) { }
}
