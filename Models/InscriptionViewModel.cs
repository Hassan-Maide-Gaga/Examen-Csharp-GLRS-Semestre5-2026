using System;
using System.ComponentModel.DataAnnotations;

namespace GestionEtudiant.Models
{
    public class InscriptionViewModel
    {
        [Required(ErrorMessage = "L'étudiant est requis")]
        [Display(Name = "Étudiant")]
        public string EtudiantMatricule { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'année scolaire est requise")]
        [Display(Name = "Année Scolaire")]
        public string AnneeScolaireCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "La classe est requise")]
        [Display(Name = "Classe")]
        public string ClasseCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le montant est requis")]
        [Range(1, 1000000, ErrorMessage = "Le montant doit être positif")]
        [Display(Name = "Montant")]
        public decimal Montant { get; set; }

        [Display(Name = "Date")]
        public DateTime Date { get; set; } = DateTime.Now;
    }
}