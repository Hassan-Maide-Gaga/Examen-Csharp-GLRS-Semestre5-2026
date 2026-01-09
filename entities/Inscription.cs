using System;

namespace demo.Entities
{
    public class Inscription
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public decimal Montant { get; set; }
        
        public string EtudiantMatricule { get; set; } = string.Empty;
        public Etudiant Etudiant { get; set; } = null!;
        
        public string AnneeScolaireCode { get; set; } = string.Empty;
        public AnneeScolaire AnneeScolaire { get; set; } = null!;
        
        public string ClasseCode { get; set; } = string.Empty;
        public Classe Classe { get; set; } = null!;

        public override string ToString()
        {
            return $"Inscription [Id={Id}, Date={Date:dd/MM/yyyy}, Montant={Montant}, " +
                   $"Etudiant={Etudiant?.Nom} {Etudiant?.Prenom}, " +
                   $"Classe={Classe?.Libelle}, Annee={AnneeScolaire?.Libelle}]";
        }
    }
}