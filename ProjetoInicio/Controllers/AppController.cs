using Microsoft.AspNetCore.Mvc;
using ProjetoInicio.Filters;

namespace ProjetoInicio.Controllers;

// Base de todos os controllers que exigem login.
[RequerLogin]
public abstract class AppController : Controller
{
    // Id do usuário logado (guardado na sessão no login)
    protected int UsuarioId => HttpContext.Session.GetInt32("UsuarioId") ?? 0;
}
