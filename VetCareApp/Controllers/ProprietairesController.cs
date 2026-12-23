using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCareApp.Data;
using VetCareApp.Models;

namespace VetCareApp.Controllers;

public class ProprietairesController : Controller
{
    private readonly VetCareDbContext _ctx;
    public ProprietairesController(VetCareDbContext ctx) => _ctx = ctx;

    public async Task<IActionResult> Index() =>
        View(await _ctx.Proprietaires.Include(p => p.Animaux).OrderBy(p => p.Nom).ToListAsync());

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var p = await _ctx.Proprietaires.Include(x => x.Animaux).FirstOrDefaultAsync(x => x.Id == id);
        if (p == null) return NotFound();
        ViewBag.TotalRegle = await _ctx.Consultations
            .Where(c => c.Animal!.ProprietaireId == id && c.Statut == StatutConsultation.Terminee)
            .SumAsync(c => c.MontantTotal) ?? 0m;
        return View(p);
    }

    public IActionResult Create() => View(new Proprietaire());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nom,Prenom,Telephone,Email,Adresse,DateInscription")] Proprietaire p)
    {
        if (!ModelState.IsValid) return View(p);
        _ctx.Add(p);
        await _ctx.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var p = await _ctx.Proprietaires.FindAsync(id);
        return p == null ? NotFound() : View(p);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Prenom,Telephone,Email,Adresse,DateInscription")] Proprietaire p)
    {
        if (id != p.Id) return NotFound();
        if (!ModelState.IsValid) return View(p);
        try { _ctx.Update(p); await _ctx.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) when (!_ctx.Proprietaires.Any(x => x.Id == id)) { return NotFound(); }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var p = await _ctx.Proprietaires.Include(x => x.Animaux).FirstOrDefaultAsync(x => x.Id == id);
        return p == null ? NotFound() : View(p);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var p = await _ctx.Proprietaires.Include(x => x.Animaux).FirstOrDefaultAsync(x => x.Id == id);
        if (p == null) return RedirectToAction(nameof(Index));
        if (p.Animaux.Any())
        {
            ViewBag.Erreur = "Suppression impossible : ce propriétaire possède encore des animaux.";
            return View(p);
        }
        try { _ctx.Remove(p); await _ctx.SaveChangesAsync(); }
        catch (DbUpdateException)
        {
            ViewBag.Erreur = "Suppression impossible : des données liées existent.";
            return View(p);
        }
        return RedirectToAction(nameof(Index));
    }
}