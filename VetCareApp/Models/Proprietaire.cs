using System.ComponentModel.DataAnnotations;

namespace VetCareApp.Models;

public class Proprietaire : Personne
{
    [Required(ErrorMessage = "L'adresse est obligatoire."), StringLength(200)]
    public string Adresse { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Date d'inscription")]
    public DateTime DateInscription { get; set; } = DateTime.Today;

    public ICollection<Animal> Animaux { get; set; } = new List<Animal>();
}