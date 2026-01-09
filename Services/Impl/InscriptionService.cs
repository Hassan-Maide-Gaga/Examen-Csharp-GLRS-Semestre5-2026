using demo.Entities;
using demo.Repositories;
using System;
using System.Collections.Generic;

namespace demo.Services.Impl
{
    public class InscriptionService : IInscriptionService
    {
        private readonly IInscriptionRepository _repository;

        public InscriptionService(IInscriptionRepository repository)
        {
            _repository = repository;
        }

        public void CreerInscription(string etudiantMatricule, string anneeScolaireCode, 
                                    string classeCode, decimal montant)
        {
            if (string.IsNullOrWhiteSpace(etudiantMatricule))
                throw new ArgumentException("Matricule de l'étudiant est requis");

            if (string.IsNullOrWhiteSpace(anneeScolaireCode))
                throw new ArgumentException("Code de l'année scolaire est requis");

            if (string.IsNullOrWhiteSpace(classeCode))
                throw new ArgumentException("Code de la classe est requis");

            if (montant <= 0)
                throw new ArgumentException("Le montant doit être positif");

            var inscription = new Inscription
            {
                Date = DateTime.Now,
                Montant = montant,
                EtudiantMatricule = etudiantMatricule,
                AnneeScolaireCode = anneeScolaireCode,
                ClasseCode = classeCode
            };

            _repository.Ajouter(inscription);
        }

        public List<Inscription> ObtenirToutesLesInscriptions()
        {
            return _repository.ObtenirToutes();
        }

        public List<Inscription> ObtenirInscriptionsParClasse(string classeCode)
        {
            if (string.IsNullOrWhiteSpace(classeCode))
                throw new ArgumentException("Code de la classe est requis");

            return _repository.ObtenirParClasse(classeCode);
        }

        public List<Etudiant> ObtenirTousLesEtudiants()
        {
            return _repository.ObtenirEtudiants();
        }

        public List<AnneeScolaire> ObtenirToutesLesAnneesScolaires()
        {
            return _repository.ObtenirAnneesScolaires();
        }

        public List<Classe> ObtenirToutesLesClasses()
        {
            return _repository.ObtenirClasses();
        }
    }
}