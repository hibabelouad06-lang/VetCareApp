using VetCareApp.Models;

namespace VetCareApp.Data;

public static class DbInitializer
{
    public static void Seed(VetCareDbContext ctx)
    {
        if (ctx.Proprietaires.Any()) return;

        var props = new[]
        {
            new Proprietaire { Nom = "Alaoui", Prenom = "Sara", Telephone = "0661000001", Email = "sara.alaoui@mail.ma", Adresse = "12 Rue Hassan, Rabat", DateInscription = DateTime.Today.AddYears(-2) },
            new Proprietaire { Nom = "Benani", Prenom = "Omar", Telephone = "0661000002", Email = "omar.benani@mail.ma", Adresse = "5 Av. Mohammed V, Salé", DateInscription = DateTime.Today.AddMonths(-8) },
            new Proprietaire { Nom = "Idrissi", Prenom = "Lina", Telephone = "0661000003", Email = "lina.idrissi@mail.ma", Adresse = "27 Bd Anfa, Casablanca", DateInscription = DateTime.Today.AddMonths(-3) }
        };
        var vets = new[]
        {
            new Veterinaire { Nom = "Tazi", Prenom = "Karim", Telephone = "0662000001", Email = "k.tazi@vetcare.ma", Matricule = "VET-001", Specialite = "Chirurgie" },
            new Veterinaire { Nom = "Fassi", Prenom = "Nada", Telephone = "0662000002", Email = "n.fassi@vetcare.ma", Matricule = "VET-002", Specialite = "Dermatologie" },
            new Veterinaire { Nom = "Amrani", Prenom = "Yassine", Telephone = "0662000003", Email = "y.amrani@vetcare.ma", Matricule = "VET-003", Specialite = "Médecine générale" }
        };
        ctx.AddRange(props); ctx.AddRange(vets); ctx.SaveChanges();

        var animaux = new[]
        {
            new Animal { Nom = "Rex", Espece = "Chien", Race = "Berger allemand", DateNaissance = DateTime.Today.AddYears(-4), Poids = 32, NumeroPuce = "250000000001", ProprietaireId = props[0].Id },
            new Animal { Nom = "Mimi", Espece = "Chat", Race = "Siamois", DateNaissance = DateTime.Today.AddYears(-2), Poids = 4.2, NumeroPuce = "250000000002", ProprietaireId = props[0].Id },
            new Animal { Nom = "Coco", Espece = "Oiseau", DateNaissance = DateTime.Today.AddMonths(-14), Poids = 0.3, ProprietaireId = props[1].Id },
            new Animal { Nom = "Bunny", Espece = "Lapin", Race = "Bélier", DateNaissance = DateTime.Today.AddMonths(-20), Poids = 2.1, ProprietaireId = props[2].Id },
            new Animal { Nom = "Luna", Espece = "Chat", DateNaissance = DateTime.Today.AddMonths(-6), Poids = 2.8, NumeroPuce = "250000000005", ProprietaireId = props[2].Id }
        };
        ctx.AddRange(animaux); ctx.SaveChanges();

        var t = DateTime.Today;
        ctx.Consultations.AddRange(
            new Consultation { DateHeure = t.AddHours(9), Motif = "Vaccin annuel", AnimalId = animaux[0].Id, VeterinaireId = vets[2].Id },
            new Consultation { DateHeure = t.AddHours(11), Motif = "Démangeaisons", AnimalId = animaux[1].Id, VeterinaireId = vets[1].Id },
            new Consultation { DateHeure = t.AddHours(15), Motif = "Contrôle de l'aile", AnimalId = animaux[2].Id, VeterinaireId = vets[0].Id },
            new Consultation { DateHeure = t.AddDays(-3).AddHours(10), Motif = "Boiterie", Diagnostic = "Entorse légère", Traitement = "Repos + anti-inflammatoire", MontantTotal = 350, Statut = StatutConsultation.Terminee, AnimalId = animaux[0].Id, VeterinaireId = vets[0].Id },
            new Consultation { DateHeure = t.AddDays(-1).AddHours(14), Motif = "Perte d'appétit", Diagnostic = "Troubles digestifs", Traitement = "Régime + probiotiques", MontantTotal = 200, Statut = StatutConsultation.Terminee, AnimalId = animaux[3].Id, VeterinaireId = vets[2].Id },
            new Consultation { DateHeure = t.AddDays(-2).AddHours(16), Motif = "Stérilisation", Statut = StatutConsultation.Annulee, AnimalId = animaux[4].Id, VeterinaireId = vets[0].Id },
            new Consultation { DateHeure = t.AddDays(2).AddHours(10), Motif = "Détartrage", AnimalId = animaux[0].Id, VeterinaireId = vets[2].Id }
        );
        ctx.SaveChanges();
    }
}