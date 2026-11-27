using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoInicio.Data;
using ProjetoInicio.Models;

namespace ProjetoInicio.Controllers;

public class CategoriasController : AppController
{
    private readonly AppDbContext _db;

    public CategoriasController(AppDbContext db)
    {
        _db = db;
    }

    private Task<Categoria?> Buscar(int id) =>
        _db.Categorias.FirstOrDefaultAsync(c => c.Id == id && c.UsuarioId == UsuarioId);

    public async Task<IActionResult> Index()
    {
        var categorias = await _db.Categorias
            .Where(c => c.UsuarioId == UsuarioId)
            .OrderBy(c => c.Tipo).ThenBy(c => c.Nome)
            .ToListAsync();
        return View(categorias);
    }

    public IActionResult Create() => View(new Categoria());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nome,Tipo")] Categoria categoria)
    {
        if (!ModelState.IsValid) return View(categoria);

        categoria.UsuarioId = UsuarioId;
        _db.Categorias.Add(categoria);
        await _db.SaveChangesAsync();

        TempData["Sucesso"] = "Categoria criada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var categoria = await Buscar(id);
        if (categoria == null) return NotFound();
        return View(categoria);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Nome,Tipo")] Categoria form)
    {
        var categoria = await Buscar(id);
        if (categoria == null) return NotFound();

        // Mudar o tipo de uma categoria já usada deixaria os lançamentos inconsistentes
        if (form.Tipo != categoria.Tipo && await _db.Lancamentos.AnyAsync(l => l.CategoriaId == id))
        {
            ModelState.AddModelError(nameof(form.Tipo), "Não é possível mudar o tipo de uma categoria que já tem lançamentos.");
        }

        if (!ModelState.IsValid)
        {
            form.Id = id;
            return View(form);
        }

        categoria.Nome = form.Nome;
        categoria.Tipo = form.Tipo;
        await _db.SaveChangesAsync();

        TempData["Sucesso"] = "Categoria atualizada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var categoria = await Buscar(id);
        if (categoria == null) return NotFound();
        return View(categoria);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var categoria = await Buscar(id);
        if (categoria == null) return NotFound();

        if (await _db.Lancamentos.AnyAsync(l => l.CategoriaId == id))
        {
            TempData["Erro"] = "Não é possível excluir uma categoria que já tem lançamentos.";
            return RedirectToAction(nameof(Index));
        }

        _db.Categorias.Remove(categoria);
        await _db.SaveChangesAsync();

        TempData["Sucesso"] = "Categoria excluída.";
        return RedirectToAction(nameof(Index));
    }
}
