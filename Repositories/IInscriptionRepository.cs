using demo.Entities;
using System.Collections.Generic;

namespace demo.Repositories
{
    public interface IInscriptionRepository
    {
        void Ajouter(Inscription inscription);
        List<Inscription> ObtenirToutes();
        List<Inscription> ObtenirParClasse(string classeCode);
        List<Etudiant> ObtenirEtudiants();
        List<AnneeScolaire> ObtenirAnneesScolaires();
        List<Classe> ObtenirClasses();
    }
}