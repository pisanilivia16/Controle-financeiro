using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProjetoInicio.Data;
using ProjetoInicio.Models;

namespace ProjetoInicio.Controllers;

public class OrcamentosController : AppController
{
    private readonly AppDbContext _db;

    public OrcamentosController(AppDbContext db)
    {
        _db = db;
    }

    private Task<Orcamento?> Buscar(int id) =>
        _db.Orcamentos.Include(o => o.Categoria)
            .FirstOrDefaultAsync(o => o.Id == id && o.UsuarioId == UsuarioId);

    // Categorias de despesa do usuário que ainda não têm orçamento
    private async Task PrepararForm()
    {
        var jaTemOrcamento = await _db.Orcamentos
            .Where(o => o.UsuarioId == UsuarioId)
            .Select(o => o.CategoriaId)
            .ToListAsync();

        ViewBag.Categorias = await _db.Categorias
            .Where(c => c.UsuarioId == UsuarioId
                        && c.Tipo == TipoLancamento.Despesa
                        && !jaTemOrcamento.Contains(c.Id))
            .OrderBy(c => c.Nome)
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Nome })
            .ToListAsync();
    }

    public async Task<IActionResult> Index(int? ano, int? mes)
    {
        var hoje = DateTime.Today;
        var a = (ano is >= 2000 and <= 2100) ? ano.Value : hoje.Year;
        var m = (mes is >= 1 and <= 12) ? mes.Value : hoje.Month;
        var inicio = new DateTime(a, m, 1);
        var fim = inicio.AddMonths(1);

        var orcamentos = await _db.Orcamentos
            .Include(o => o.Categoria)
            .Where(o => o.UsuarioId == UsuarioId)
            .OrderBy(o => o.Categoria!.Nome)
            .ToListAsync();

        var gastos = await _db.Lancamentos
            .Where(l => l.UsuarioId == UsuarioId
                        && l.Tipo == TipoLancamento.Despesa
                        && l.Data >= inicio && l.Data < fim)
            .GroupBy(l => l.CategoriaId)
            .Select(g => new { CategoriaId = g.Key, Total = g.Sum(l => l.Valor) })
            .ToListAsync();

        foreach (var o in orcamentos)
        {
            o.Gasto = gastos.FirstOrDefault(g => g.CategoriaId == o.CategoriaId)?.Total ?? 0;
        }

        ViewBag.Mes = inicio;
        return View(orcamentos);
    }

    public async Task<IActionResult> Create()
    {
        await PrepararForm();
        return View(new Orcamento());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CategoriaId,Limite")] Orcamento orcamento)
    {
        var categoria = await _db.Categorias
            .FirstOrDefaultAsync(c => c.Id == orcamento.CategoriaId && c.UsuarioId == UsuarioId);

        if (categoria == null || categoria.Tipo != TipoLancamento.Despesa)
            ModelState.AddModelError(nameof(orcamento.CategoriaId), "Selecione uma categoria de despesa.");
        else if (await _db.Orcamentos.AnyAsync(o => o.CategoriaId == orcamento.CategoriaId && o.UsuarioId == UsuarioId))
            ModelState.AddModelError(nameof(orcamento.CategoriaId), "Essa categoria já tem orçamento.");

        if (!ModelState.IsValid)
        {
            await PrepararForm();
            return View(orcamento);
        }

        orcamento.UsuarioId = UsuarioId;
        _db.Orcamentos.Add(orcamento);
        await _db.SaveChangesAsync();

        TempData["Sucesso"] = "Orçamento criado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var orcamento = await Buscar(id);
        if (orcamento == null) return NotFound();
        return View(orcamento);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Limite")] Orcamento form)
    {
        var orcamento = await Buscar(id);
        if (orcamento == null) return NotFound();

        if (!ModelState.IsValid)
        {
            form.Id = id;
            form.Categoria = orcamento.Categoria;
            return View(form);
        }

        orcamento.Limite = form.Limite;
        await _db.SaveChangesAsync();

        TempData["Sucesso"] = "Orçamento atualizado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var orcamento = await Buscar(id);
        if (orcamento == null) return NotFound();
        return View(orcamento);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var orcamento = await Buscar(id);
        if (orcamento == null) return NotFound();

        _db.Orcamentos.Remove(orcamento);
        await _db.SaveChangesAsync();

        TempData["Sucesso"] = "Orçamento excluído.";
        return RedirectToAction(nameof(Index));
    }
}
