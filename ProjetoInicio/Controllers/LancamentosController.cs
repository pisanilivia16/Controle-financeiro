using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProjetoInicio.Data;
using ProjetoInicio.Helpers;
using ProjetoInicio.Models;

namespace ProjetoInicio.Controllers;

public class LancamentosController : AppController
{
    private readonly AppDbContext _db;

    public LancamentosController(AppDbContext db)
    {
        _db = db;
    }

    private Task<Lancamento?> Buscar(int id) =>
        _db.Lancamentos.FirstOrDefaultAsync(l => l.Id == id && l.UsuarioId == UsuarioId);

    // Monta as listas de conta e categoria (só as do usuário logado)
    private async Task<(List<SelectListItem> contas, List<SelectListItem> categorias)> CarregarListas()
    {
        var contas = await _db.Contas
            .Where(c => c.UsuarioId == UsuarioId)
            .OrderBy(c => c.Nome)
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Nome })
            .ToListAsync();

        var cats = await _db.Categorias
            .Where(c => c.UsuarioId == UsuarioId)
            .OrderBy(c => c.Tipo).ThenBy(c => c.Nome)
            .ToListAsync();
        var categorias = cats
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = $"{c.Nome} ({c.Tipo.Nome()})" })
            .ToList();

        return (contas, categorias);
    }

    private async Task PrepararForm()
    {
        var (contas, categorias) = await CarregarListas();
        ViewBag.Contas = contas;
        ViewBag.Categorias = categorias;
    }

    // Garante que conta e categoria escolhidas são do usuário e que o tipo bate
    private async Task ValidarVinculos(Lancamento l)
    {
        if (!await _db.Contas.AnyAsync(c => c.Id == l.ContaId && c.UsuarioId == UsuarioId))
            ModelState.AddModelError(nameof(l.ContaId), "Selecione uma conta válida.");

        var categoria = await _db.Categorias
            .FirstOrDefaultAsync(c => c.Id == l.CategoriaId && c.UsuarioId == UsuarioId);
        if (categoria == null)
            ModelState.AddModelError(nameof(l.CategoriaId), "Selecione uma categoria válida.");
        else if (categoria.Tipo != l.Tipo)
            ModelState.AddModelError(nameof(l.CategoriaId), "A categoria precisa ser do mesmo tipo do lançamento.");
    }

    // Consulta com os filtros da tela (usada na lista e na exportação)
    private IQueryable<Lancamento> Filtrar(DateTime? de, DateTime? ate, TipoLancamento? tipo, int? contaId, int? categoriaId)
    {
        var query = _db.Lancamentos
            .Include(l => l.Conta)
            .Include(l => l.Categoria)
            .Where(l => l.UsuarioId == UsuarioId);

        if (de.HasValue) query = query.Where(l => l.Data >= de.Value.Date);
        if (ate.HasValue) query = query.Where(l => l.Data < ate.Value.Date.AddDays(1));
        if (tipo.HasValue) query = query.Where(l => l.Tipo == tipo.Value);
        if (contaId.HasValue) query = query.Where(l => l.ContaId == contaId.Value);
        if (categoriaId.HasValue) query = query.Where(l => l.CategoriaId == categoriaId.Value);

        return query;
    }

    public async Task<IActionResult> Index(DateTime? de, DateTime? ate, TipoLancamento? tipo, int? contaId, int? categoriaId)
    {
        var lista = await Filtrar(de, ate, tipo, contaId, categoriaId)
            .OrderByDescending(l => l.Data).ThenByDescending(l => l.Id)
            .ToListAsync();

        var (contas, categorias) = await CarregarListas();

        var modelo = new LancamentosFiltroViewModel
        {
            De = de,
            Ate = ate,
            Tipo = tipo,
            ContaId = contaId,
            CategoriaId = categoriaId,
            Lancamentos = lista,
            Contas = contas,
            Categorias = categorias,
            TotalReceitas = lista.Where(l => l.Tipo == TipoLancamento.Receita).Sum(l => l.Valor),
            TotalDespesas = lista.Where(l => l.Tipo == TipoLancamento.Despesa).Sum(l => l.Valor)
        };
        return View(modelo);
    }

    // Exporta os lançamentos (com os mesmos filtros da lista) em CSV para abrir no Excel
    public async Task<IActionResult> ExportarCsv(DateTime? de, DateTime? ate, TipoLancamento? tipo, int? contaId, int? categoriaId)
    {
        var lista = await Filtrar(de, ate, tipo, contaId, categoriaId)
            .OrderBy(l => l.Data).ThenBy(l => l.Id)
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Data;Descrição;Tipo;Categoria;Conta;Valor");
        foreach (var l in lista)
        {
            sb.AppendLine(string.Join(";", new[]
            {
                l.Data.ToString("dd/MM/yyyy"),
                CampoCsv(l.Descricao),
                l.Tipo.Nome(),
                CampoCsv(l.Categoria?.Nome),
                CampoCsv(l.Conta?.Nome),
                l.Valor.ToString("F2")
            }));
        }

        // BOM no início para o Excel reconhecer os acentos (UTF-8)
        var bytes = new UTF8Encoding(true).GetPreamble()
            .Concat(Encoding.UTF8.GetBytes(sb.ToString()))
            .ToArray();
        return File(bytes, "text/csv", $"lancamentos-{DateTime.Today:yyyyMMdd}.csv");
    }

    // Coloca entre aspas e neutraliza textos que o Excel interpretaria como fórmula (=, +, -, @)
    private static string CampoCsv(string? valor)
    {
        valor ??= string.Empty;
        if (valor.Length > 0 && "=+-@\t\r".Contains(valor[0]))
            valor = "'" + valor;
        return "\"" + valor.Replace("\"", "\"\"") + "\"";
    }

    public async Task<IActionResult> Create()
    {
        await PrepararForm();
        return View(new Lancamento { Data = DateTime.Today });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Descricao,Valor,Data,Tipo,ContaId,CategoriaId")] Lancamento lancamento)
    {
        await ValidarVinculos(lancamento);
        if (!ModelState.IsValid)
        {
            await PrepararForm();
            return View(lancamento);
        }

        lancamento.UsuarioId = UsuarioId;
        _db.Lancamentos.Add(lancamento);
        await _db.SaveChangesAsync();

        TempData["Sucesso"] = "Lançamento salvo.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var lancamento = await Buscar(id);
        if (lancamento == null) return NotFound();

        await PrepararForm();
        return View(lancamento);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Descricao,Valor,Data,Tipo,ContaId,CategoriaId")] Lancamento form)
    {
        var lancamento = await Buscar(id);
        if (lancamento == null) return NotFound();

        await ValidarVinculos(form);
        if (!ModelState.IsValid)
        {
            form.Id = id;
            await PrepararForm();
            return View(form);
        }

        lancamento.Descricao = form.Descricao;
        lancamento.Valor = form.Valor;
        lancamento.Data = form.Data;
        lancamento.Tipo = form.Tipo;
        lancamento.ContaId = form.ContaId;
        lancamento.CategoriaId = form.CategoriaId;
        await _db.SaveChangesAsync();

        TempData["Sucesso"] = "Lançamento atualizado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var lancamento = await _db.Lancamentos
            .Include(l => l.Conta).Include(l => l.Categoria)
            .FirstOrDefaultAsync(l => l.Id == id && l.UsuarioId == UsuarioId);
        if (lancamento == null) return NotFound();
        return View(lancamento);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var lancamento = await Buscar(id);
        if (lancamento == null) return NotFound();

        _db.Lancamentos.Remove(lancamento);
        await _db.SaveChangesAsync();

        TempData["Sucesso"] = "Lançamento excluído.";
        return RedirectToAction(nameof(Index));
    }
}
