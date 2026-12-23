using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VetCareApp.Models;

public abstract class Personne
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire."), StringLength(60)]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prénom est obligatoire."), StringLength(60)]
    [Display(Name = "Prénom")]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le téléphone est obligatoire."), Phone, StringLength(20)]
    [Display(Name = "Téléphone")]
    public string Telephone { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'e-mail est obligatoire."), EmailAddress, StringLength(120)]
    public string Email { get; set; } = string.Empty;

    [NotMapped]
    [Display(Name = "Nom complet")]
    public string NomComplet => $"{Prenom} {Nom}";
}