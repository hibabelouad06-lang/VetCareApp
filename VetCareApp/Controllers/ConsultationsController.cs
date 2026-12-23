using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetCareApp.Data;
using VetCareApp.Models;

namespace VetCareApp.Controllers;

public class ConsultationsController : Controller
{
    private readonly VetCareDbContext _ctx;
    public ConsultationsController(VetCareDbContext ctx) => _ctx = ctx;

    private async Task LoadLists(int? animal = null, int? vet = null)
    {
        ViewBag.Animaux = new SelectList(await _ctx.Animaux.OrderBy(a => a.Nom).ToListAsync(), "Id", "Nom", animal);
        ViewBag.Veterinaires = new SelectList(await _ctx.Veterinaires.OrderBy(v => v.Nom).ToListAsync(), "Id", "NomComplet", vet);
    }

    public async Task<IActionResult> Index() =>
        View(await _ctx.Consultations.Include(c => c.Animal).Include(c => c.Veterinaire)
            .OrderByDescending(c => c.DateHeure).ToListAsync());

    public async Task<IActionResult> Create()
    {
        await LoadLists();
        return View(new Consultation { DateHeure = DateTime.Today.AddDays(1).AddHours(9) });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("DateHeure,Motif,AnimalId,VeterinaireId")] Consultation c)
    {
        if (!await _ctx.Animaux.AnyAsync(a => a.Id == c.AnimalId))
            ModelState.AddModelError(nameof(c.AnimalId), "Animal invalide.");
        if (!await _ctx.Veterinaires.AnyAsync(v => v.Id == c.VeterinaireId))
            ModelState.AddModelError(nameof(c.VeterinaireId), "Vétérinaire invalide.");
        if (!ModelState.IsValid) { await LoadLists(c.AnimalId, c.VeterinaireId); return View(c); }
        c.Statut = StatutConsultation.Planifiee;
        _ctx.Add(c);
        await _ctx.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: Consultations/Cloturer/5
    public async Task<IActionResult> Cloturer(int? id)
    {
        if (id == null) return NotFound();
        var c = await _ctx.Consultations.Include(x => x.Animal).Include(x => x.Veterinaire)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (c == null) return NotFound();
        if (c.Statut != StatutConsultation.Planifiee)
        {
            TempData["Erreur"] = "Seule une consultation planifiée peut être clôturée.";
            return RedirectToAction(nameof(Index));
        }
        return View(c);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cloturer(int id, string? diagnostic, string? traitement, decimal? montantTotal)
    {
        var c = await _ctx.Consultations.Include(x => x.Animal).Include(x => x.Veterinaire)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (c == null) return NotFound();
        if (c.Statut != StatutConsultation.Planifiee)
        {
            TempData["Erreur"] = "Seule une consultation planifiée peut être clôturée.";
            return RedirectToAction(nameof(Index));
        }

        if (string.IsNullOrWhiteSpace(diagnostic))
            ModelState.AddModelError("Diagnostic", "Le diagnostic est obligatoire.");
        if (string.IsNullOrWhiteSpace(traitement))
            ModelState.AddModelError("Traitement", "Le traitement prescrit est obligatoire.");
        if (montantTotal == null || montantTotal < 0)
            ModelState.AddModelError("MontantTotal", "Le montant final facturé est obligatoire.");

        c.Diagnostic = diagnostic; c.Traitement = traitement; c.MontantTotal = montantTotal;
        if (!ModelState.IsValid) return View(c);

        c.Statut = StatutConsultation.Terminee;
        await _ctx.SaveChangesAsync();
        TempData["Succes"] = "Consultation clôturée.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Annuler(int id)
    {
        var c = await _ctx.Consultations.FindAsync(id);
        if (c == null) return NotFound();
        if (c.Statut != StatutConsultation.Planifiee)
        {
            TempData["Erreur"] = "Seule une consultation planifiée peut être annulée.";
            return RedirectToAction(nameof(Index));
        }
        c.Statut = StatutConsultation.Annulee;
        await _ctx.SaveChangesAsync();
        TempData["Succes"] = "Consultation annulée.";
        return RedirectToAction(nameof(Index));
    }
}