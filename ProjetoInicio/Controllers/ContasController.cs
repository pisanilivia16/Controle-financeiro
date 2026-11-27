using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoInicio.Data;
using ProjetoInicio.Models;

namespace ProjetoInicio.Controllers;

public class ContasController : AppController
{
    private readonly AppDbContext _db;

    public ContasController(AppDbContext db)
    {
        _db = db;
    }

    // Busca a conta SÓ se for do usuário logado (evita acessar dado de outra pessoa pela URL)
    private Task<ContaFinanceira?> Buscar(int id) =>
        _db.Contas.FirstOrDefaultAsync(c => c.Id == id && c.UsuarioId == UsuarioId);

    public async Task<IActionResult> Index()
    {
        var contas = await _db.Contas
            .Where(c => c.UsuarioId == UsuarioId)
            .OrderBy(c => c.Nome)
            .ToListAsync();

        var movimento = await _db.Lancamentos
            .Where(l => l.UsuarioId == UsuarioId)
            .GroupBy(l => l.ContaId)
            .Select(g => new
            {
                ContaId = g.Key,
                Total = g.Sum(l => l.Tipo == TipoLancamento.Receita ? l.Valor : -l.Valor)
            })
            .ToListAsync();

        foreach (var conta in contas)
        {
            var total = movimento.FirstOrDefault(m => m.ContaId == conta.Id)?.Total ?? 0;
            conta.SaldoAtual = conta.SaldoInicial + total;
        }

        return View(contas);
    }

    public IActionResult Create() => View(new ContaFinanceira());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nome,Tipo,SaldoInicial")] ContaFinanceira conta)
    {
        if (!ModelState.IsValid) return View(conta);

        conta.UsuarioId = UsuarioId;
        _db.Contas.Add(conta);
        await _db.SaveChangesAsync();

        TempData["Sucesso"] = "Conta criada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var conta = await Buscar(id);
        if (conta == null) return NotFound();
        return View(conta);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Nome,Tipo,SaldoInicial")] ContaFinanceira form)
    {
        var conta = await Buscar(id);
        if (conta == null) return NotFound();

        if (!ModelState.IsValid)
        {
            form.Id = id;
            return View(form);
        }

        conta.Nome = form.Nome;
        conta.Tipo = form.Tipo;
        conta.SaldoInicial = form.SaldoInicial;
        await _db.SaveChangesAsync();

        TempData["Sucesso"] = "Conta atualizada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var conta = await Buscar(id);
        if (conta == null) return NotFound();
        return View(conta);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var conta = await Buscar(id);
        if (conta == null) return NotFound();

        if (await _db.Lancamentos.AnyAsync(l => l.ContaId == id))
        {
            TempData["Erro"] = "Não é possível excluir uma conta que já tem lançamentos.";
            return RedirectToAction(nameof(Index));
        }

        _db.Contas.Remove(conta);
        await _db.SaveChangesAsync();

        TempData["Sucesso"] = "Conta excluída.";
        return RedirectToAction(nameof(Index));
    }
}
