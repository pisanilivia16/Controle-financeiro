using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoInicio.Data;
using ProjetoInicio.Filters;
using ProjetoInicio.Models;

namespace ProjetoInicio.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db)
    {
        _db = db;
    }

    // Dashboard: resumo do mês do usuário logado
    [RequerLogin]
    public async Task<IActionResult> Index(int? ano, int? mes)
    {
        var usuarioId = HttpContext.Session.GetInt32("UsuarioId") ?? 0;

        var hoje = DateTime.Today;
        var a = (ano is >= 2000 and <= 2100) ? ano.Value : hoje.Year;
        var m = (mes is >= 1 and <= 12) ? mes.Value : hoje.Month;
        var inicio = new DateTime(a, m, 1);
        var fim = inicio.AddMonths(1);

        var doMes = _db.Lancamentos
            .Where(l => l.UsuarioId == usuarioId && l.Data >= inicio && l.Data < fim);

        var receitas = await doMes.Where(l => l.Tipo == TipoLancamento.Receita)
            .SumAsync(l => (decimal?)l.Valor) ?? 0;
        var despesas = await doMes.Where(l => l.Tipo == TipoLancamento.Despesa)
            .SumAsync(l => (decimal?)l.Valor) ?? 0;

        var porCategoria = await doMes.Where(l => l.Tipo == TipoLancamento.Despesa)
            .GroupBy(l => l.Categoria!.Nome)
            .Select(g => new CategoriaTotal { Nome = g.Key, Total = g.Sum(l => l.Valor) })
            .OrderByDescending(c => c.Total)
            .ToListAsync();

        var ultimos = await doMes
            .Include(l => l.Categoria)
            .Include(l => l.Conta)
            .OrderByDescending(l => l.Data).ThenByDescending(l => l.Id)
            .Take(5)
            .ToListAsync();

        var modelo = new DashboardViewModel
        {
            Mes = inicio,
            TotalReceitas = receitas,
            TotalDespesas = despesas,
            DespesasPorCategoria = porCategoria,
            Ultimos = ultimos
        };
        return View(modelo);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
