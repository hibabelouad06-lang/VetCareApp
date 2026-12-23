using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VetCareApp.Models;

public class Animal
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire."), StringLength(60)]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'espèce est obligatoire."), StringLength(40)]
    [Display(Name = "Espèce")]
    public string Espece { get; set; } = string.Empty;

    [StringLength(60)]
    public string? Race { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Date de naissance")]
    public DateTime DateNaissance { get; set; } = DateTime.Today;

    [Range(0.01, 500, ErrorMessage = "Le poids doit être compris entre 0,01 et 500 kg.")]
    [Display(Name = "Poids (kg)")]
    public double Poids { get; set; }

    [StringLength(30)]
    [Display(Name = "N° de puce")]
    public string? NumeroPuce { get; set; }

    [Display(Name = "Propriétaire")]
    public int ProprietaireId { get; set; }
    public Proprietaire? Proprietaire { get; set; }

    public ICollection<Consultation> Consultations { get; set; } = new List<Consultation>();

    [NotMapped]
    [Display(Name = "Âge")]
    public string AgeFormate
    {
        get
        {
            var today = DateTime.Today;
            int mois = (today.Year - DateNaissance.Year) * 12 + today.Month - DateNaissance.Month;
            if (today.Day < DateNaissance.Day) mois--;
            if (mois < 0) mois = 0;
            int ans = mois / 12, m = mois % 12;
            if (ans == 0) return $"{m} mois";
            return m == 0 ? $"{ans} an{(ans > 1 ? "s" : "")}" : $"{ans} an{(ans > 1 ? "s" : "")} {m} mois";
        }
    }
}