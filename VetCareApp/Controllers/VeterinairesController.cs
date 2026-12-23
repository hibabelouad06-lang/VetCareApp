using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCareApp.Data;
using VetCareApp.Models;

namespace VetCareApp.Controllers;

public class VeterinairesController : Controller
{
    private readonly VetCareDbContext _ctx;
    public VeterinairesController(VetCareDbContext ctx) => _ctx = ctx;

    public async Task<IActionResult> Index() =>
        View(await _ctx.Veterinaires.OrderBy(v => v.Nom).ToListAsync());

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var v = await _ctx.Veterinaires.FindAsync(id);
        if (v == null) return NotFound();
        ViewBag.Agenda = await _ctx.Consultations.Include(c => c.Animal)
            .Where(c => c.VeterinaireId == id && c.Statut == StatutConsultation.Planifiee && c.DateHeure >= DateTime.Now)
            .OrderBy(c => c.DateHeure).ToListAsync();
        return View(v);
    }

    public IActionResult Create() => View(new Veterinaire());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nom,Prenom,Telephone,Email,Matricule,Specialite")] Veterinaire v)
    {
        if (await _ctx.Veterinaires.AnyAsync(x => x.Matricule == v.Matricule))
            ModelState.AddModelError(nameof(v.Matricule), "Ce matricule existe déjà.");
        if (!ModelState.IsValid) return View(v);
        _ctx.Add(v);
        await _ctx.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var v = await _ctx.Veterinaires.FindAsync(id);
        return v == null ? NotFound() : View(v);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Prenom,Telephone,Email,Matricule,Specialite")] Veterinaire v)
    {
        if (id != v.Id) return NotFound();
        if (await _ctx.Veterinaires.AnyAsync(x => x.Matricule == v.Matricule && x.Id != id))
            ModelState.AddModelError(nameof(v.Matricule), "Ce matricule existe déjà.");
        if (!ModelState.IsValid) return View(v);
        _ctx.Update(v);
        await _ctx.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var v = await _ctx.Veterinaires.FindAsync(id);
        return v == null ? NotFound() : View(v);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var v = await _ctx.Veterinaires.FindAsync(id);
        if (v == null) return RedirectToAction(nameof(Index));
        if (await _ctx.Consultations.AnyAsync(c => c.VeterinaireId == id))
        {
            ViewBag.Erreur = "Suppression impossible : ce vétérinaire a un historique de consultations.";
            return View(v);
        }
        _ctx.Remove(v);
        await _ctx.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}