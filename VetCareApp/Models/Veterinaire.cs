using System.ComponentModel.DataAnnotations;

namespace VetCareApp.Models;

public class Veterinaire : Personne
{
    [Required(ErrorMessage = "Le matricule est obligatoire."), StringLength(30)]
    public string Matricule { get; set; } = string.Empty;

    [Required(ErrorMessage = "La spécialité est obligatoire."), StringLength(80)]
    [Display(Name = "Spécialité")]
    public string Specialite { get; set; } = string.Empty;

    public ICollection<Consultation> Consultations { get; set; } = new List<Consultation>();
}