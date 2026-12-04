using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoInicio.Data;
using ProjetoInicio.Models;

namespace ProjetoInicio.Controllers;

public class MetasController : AppController
{
    private readonly AppDbContext _db;

    public MetasController(AppDbContext db)
    {
        _db = db;
    }

    private Task<Meta?> Buscar(int id) =>
        _db.Metas.FirstOrDefaultAsync(m => m.Id == id && m.UsuarioId == UsuarioId);

    public async Task<IActionResult> Index()
    {
        var metas = await _db.Metas
            .Where(m => m.UsuarioId == UsuarioId)
            .OrderBy(m => m.Prazo == null).ThenBy(m => m.Prazo).ThenBy(m => m.Nome)
            .ToListAsync();
        return View(metas);
    }

    public IActionResult Create() => View(new Meta());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nome,ValorAlvo,ValorAtual,Prazo")] Meta meta)
    {
        if (!ModelState.IsValid) return View(meta);

        meta.UsuarioId = UsuarioId;
        _db.Metas.Add(meta);
        await _db.SaveChangesAsync();

        TempData["Sucesso"] = "Meta criada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var meta = await Buscar(id);
        if (meta == null) return NotFound();
        return View(meta);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Nome,ValorAlvo,ValorAtual,Prazo")] Meta form)
    {
        var meta = await Buscar(id);
        if (meta == null) return NotFound();

        if (!ModelState.IsValid)
        {
            form.Id = id;
            return View(form);
        }

        meta.Nome = form.Nome;
        meta.ValorAlvo = form.ValorAlvo;
        meta.ValorAtual = form.ValorAtual;
        meta.Prazo = form.Prazo;
        await _db.SaveChangesAsync();

        TempData["Sucesso"] = "Meta atualizada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var meta = await Buscar(id);
        if (meta == null) return NotFound();
        return View(meta);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var meta = await Buscar(id);
        if (meta == null) return NotFound();

        _db.Metas.Remove(meta);
        await _db.SaveChangesAsync();

        TempData["Sucesso"] = "Meta excluída.";
        return RedirectToAction(nameof(Index));
    }
}
