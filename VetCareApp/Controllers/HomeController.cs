using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCareApp.Data;
using VetCareApp.Models;

namespace VetCareApp.Controllers;

public class HomeController : Controller
{
    private readonly VetCareDbContext _ctx;
    public HomeController(VetCareDbContext ctx) => _ctx = ctx;

    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;
        var debutMois = new DateTime(today.Year, today.Month, 1);
        var finMois = debutMois.AddMonths(1);

        ViewBag.NbProprietaires = await _ctx.Proprietaires.CountAsync();
        ViewBag.NbVeterinaires = await _ctx.Veterinaires.CountAsync();
        ViewBag.NbAnimaux = await _ctx.Animaux.CountAsync();
        ViewBag.ChiffreAffairesMois = await _ctx.Consultations
            .Where(c => c.Statut == StatutConsultation.Terminee
                        && c.DateHeure >= debutMois && c.DateHeure < finMois)
            .SumAsync(c => c.MontantTotal) ?? 0m;

        var duJour = await _ctx.Consultations
            .Include(c => c.Animal).Include(c => c.Veterinaire)
            .Where(c => c.DateHeure >= today && c.DateHeure < today.AddDays(1))
            .OrderBy(c => c.DateHeure)
            .ToListAsync();

        return View(duJour);
    }

    public IActionResult Error() => View();
}