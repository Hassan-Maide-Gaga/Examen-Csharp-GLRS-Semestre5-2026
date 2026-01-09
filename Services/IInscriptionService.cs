using demo.Entities;
using System.Collections.Generic;

namespace demo.Services
{
    public interface IInscriptionService
    {
        void CreerInscription(string etudiantMatricule, string anneeScolaireCode, 
                             string classeCode, decimal montant);
        List<Inscription> ObtenirToutesLesInscriptions();
        List<Inscription> ObtenirInscriptionsParClasse(string classeCode);
        List<Etudiant> ObtenirTousLesEtudiants();
        List<AnneeScolaire> ObtenirToutesLesAnneesScolaires();
        List<Classe> ObtenirToutesLesClasses();
    }
}