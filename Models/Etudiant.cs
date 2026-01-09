using System.ComponentModel.DataAnnotations;

namespace GestionScolaireWeb.Models
{
    public class Etudiant
    {
        [Required(ErrorMessage = "Le matricule est requis")]
        [Display(Name = "Matricule")]
        public string Matricule { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le nom est requis")]
        [Display(Name = "Nom")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est requis")]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = string.Empty;
    }
}