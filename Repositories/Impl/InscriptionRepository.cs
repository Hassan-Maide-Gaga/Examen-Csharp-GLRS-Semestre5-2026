using demo.Data;
using demo.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace demo.Repositories.Impl
{
    public class InscriptionRepository : IInscriptionRepository
    {
        private readonly ApplicationDbContext _context;

        public InscriptionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public void Ajouter(Inscription inscription)
        {
            _context.Inscriptions.Add(inscription);
            _context.SaveChanges();
        }

        public List<Inscription> ObtenirToutes()
        {
            return _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Classe)
                .Include(i => i.AnneeScolaire)
                .AsNoTracking()
                .ToList();
        }

        public List<Inscription> ObtenirParClasse(string classeCode)
        {
            return _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Classe)
                .Include(i => i.AnneeScolaire)
                .Where(i => i.ClasseCode == classeCode)
                .AsNoTracking()
                .ToList();
        }

        public List<Etudiant> ObtenirEtudiants()
        {
            return _context.Etudiants
                .AsNoTracking()
                .ToList();
        }

        public List<AnneeScolaire> ObtenirAnneesScolaires()
        {
            return _context.AnneesScolaires
                .AsNoTracking()
                .ToList();
        }

        public List<Classe> ObtenirClasses()
        {
            return _context.Classes
                .AsNoTracking()
                .ToList();
        }
    }
}