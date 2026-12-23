using System.ComponentModel.DataAnnotations;

namespace VetCareApp.Models;

public class Consultation
{
    public int Id { get; set; }

    [DataType(DataType.DateTime)]
    [Display(Name = "Date et heure")]
    public DateTime DateHeure { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Le motif est obligatoire."), StringLength(250)]
    public string Motif { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Diagnostic { get; set; }

    [StringLength(1000)]
    public string? Traitement { get; set; }

    [DataType(DataType.Currency)]
    [Range(0, 100000, ErrorMessage = "Montant invalide.")]
    [Display(Name = "Montant total (MAD)")]
    public decimal? MontantTotal { get; set; }

    public StatutConsultation Statut { get; set; } = StatutConsultation.Planifiee;

    [Display(Name = "Animal")]
    public int AnimalId { get; set; }
    public Animal? Animal { get; set; }

    [Display(Name = "Vétérinaire")]
    public int VeterinaireId { get; set; }
    public Veterinaire? Veterinaire { get; set; }
}