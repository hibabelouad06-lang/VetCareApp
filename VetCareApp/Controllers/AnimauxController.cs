using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetCareApp.Data;
using VetCareApp.Models;

namespace VetCareApp.Controllers;

public class AnimauxController : Controller
{
    private readonly VetCareDbContext _ctx;
    public AnimauxController(VetCareDbContext ctx) => _ctx = ctx;

    private async Task LoadProprietaires(int? selected = null)
    {
        var list = await _ctx.Proprietaires.OrderBy(p => p.Nom).ToListAsync();
        ViewBag.Proprietaires = new SelectList(list, "Id", "NomComplet", selected);
    }

    public async Task<IActionResult> Index(string? recherche, string? espece)
    {
        var q = _ctx.Animaux.Include(a => a.Proprietaire).AsQueryable();
        if (!string.IsNullOrWhiteSpace(recherche))
            q = q.Where(a => a.Nom.Contains(recherche) || (a.Race != null && a.Race.Contains(recherche)));
        if (!string.IsNullOrWhiteSpace(espece))
            q = q.Where(a => a.Espece == espece);

        ViewBag.Recherche = recherche;
        ViewBag.Especes = new SelectList(await _ctx.Animaux.Select(a => a.Espece).Distinct().OrderBy(e => e).ToListAsync(), espece);
        return View(await q.OrderBy(a => a.Nom).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var a = await _ctx.Animaux.Include(x => x.Proprietaire)
            .Include(x => x.Consultations).ThenInclude(c => c.Veterinaire)
            .FirstOrDefaultAsync(x => x.Id == id);
        return a == null ? NotFound() : View(a);
    }

    public async Task<IActionResult> Create()
    {
        await LoadProprietaires();
        return View(new Animal());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nom,Espece,Race,DateNaissance,Poids,NumeroPuce,ProprietaireId")] Animal a)
    {
        if (!string.IsNullOrWhiteSpace(a.NumeroPuce) && await _ctx.Animaux.AnyAsync(x => x.NumeroPuce == a.NumeroPuce))
            ModelState.AddModelError(nameof(a.NumeroPuce), "Ce numéro de puce existe déjà.");
        if (a.DateNaissance > DateTime.Today)
            ModelState.AddModelError(nameof(a.DateNaissance), "La date de naissance ne peut pas être dans le futur.");
        if (!ModelState.IsValid) { await LoadProprietaires(a.ProprietaireId); return View(a); }
        if (string.IsNullOrWhiteSpace(a.NumeroPuce)) a.NumeroPuce = null;
        _ctx.Add(a);
        await _ctx.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var a = await _ctx.Animaux.FindAsync(id);
        if (a == null) return NotFound();
        await LoadProprietaires(a.ProprietaireId);
        return View(a);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Espece,Race,DateNaissance,Poids,NumeroPuce,ProprietaireId")] Animal a)
    {
        if (id != a.Id) return NotFound();
        if (!string.IsNullOrWhiteSpace(a.NumeroPuce) && await _ctx.Animaux.AnyAsync(x => x.NumeroPuce == a.NumeroPuce && x.Id != id))
            ModelState.AddModelError(nameof(a.NumeroPuce), "Ce numéro de puce existe déjà.");
        if (!ModelState.IsValid) { await LoadProprietaires(a.ProprietaireId); return View(a); }
        if (string.IsNullOrWhiteSpace(a.NumeroPuce)) a.NumeroPuce = null;
        _ctx.Update(a);
        await _ctx.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var a = await _ctx.Animaux.Include(x => x.Proprietaire).FirstOrDefaultAsync(x => x.Id == id);
        return a == null ? NotFound() : View(a);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var a = await _ctx.Animaux.Include(x => x.Proprietaire).FirstOrDefaultAsync(x => x.Id == id);
        if (a == null) return RedirectToAction(nameof(Index));
        if (await _ctx.Consultations.AnyAsync(c => c.AnimalId == id))
        {
            ViewBag.Erreur = "Suppression impossible : cet animal a un historique médical.";
            return View(a);
        }
        _ctx.Remove(a);
        await _ctx.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}