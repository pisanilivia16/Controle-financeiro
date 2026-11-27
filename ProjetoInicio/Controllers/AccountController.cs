using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoInicio.Data;
using ProjetoInicio.Models;
using ProjetoInicio.Services;

namespace ProjetoInicio.Controllers;

// Login, cadastro e logout.
// VITÓRIA: a parte de hash está em Services/SenhaService.cs e a de sessão em Program.cs.
// Aqui só mexer se precisar mudar o fluxo (ex.: reforçar a sessão no login).
public class AccountController : Controller
{
    private readonly AppDbContext _db;
    private readonly ISenhaService _senhas;

    public AccountController(AppDbContext db, ISenhaService senhas)
    {
        _db = db;
        _senhas = senhas;
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var email = model.Email.Trim().ToLowerInvariant();
        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

        if (usuario == null || !_senhas.Verificar(model.Senha, usuario.SenhaHash))
        {
            ModelState.AddModelError(string.Empty, "E-mail ou senha inválidos.");
            return View(model);
        }

        HttpContext.Session.Clear();
        HttpContext.Session.SetInt32("UsuarioId", usuario.Id);
        HttpContext.Session.SetString("UsuarioNome", usuario.Nome);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Cadastro() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastro(CadastroViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var email = model.Email.Trim().ToLowerInvariant();
        if (await _db.Usuarios.AnyAsync(u => u.Email == email))
        {
            ModelState.AddModelError(nameof(model.Email), "Já existe uma conta com esse e-mail.");
            return View(model);
        }

        var usuario = new Usuario
        {
            Nome = model.Nome.Trim(),
            Email = email,
            SenhaHash = _senhas.Hash(model.Senha)
        };

        // Dados iniciais para o usuário já poder lançar algo
        usuario.Contas.Add(new ContaFinanceira { Nome = "Carteira", Tipo = TipoConta.Carteira, SaldoInicial = 0 });
        foreach (var nome in new[] { "Salário", "Outras receitas" })
            usuario.Categorias.Add(new Categoria { Nome = nome, Tipo = TipoLancamento.Receita });
        foreach (var nome in new[] { "Alimentação", "Transporte", "Moradia", "Saúde", "Educação", "Lazer" })
            usuario.Categorias.Add(new Categoria { Nome = nome, Tipo = TipoLancamento.Despesa });

        _db.Usuarios.Add(usuario);
        await _db.SaveChangesAsync();

        TempData["Sucesso"] = "Conta criada! Entre com seu e-mail e senha.";
        return RedirectToAction(nameof(Login));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }
}
