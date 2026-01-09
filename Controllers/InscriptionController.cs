using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Linq;
using demo.Entities;
using demo.Services;
using GestionEtudiant.Models;

namespace GestionEtudiant.Controllers
{
    public class InscriptionController : Controller
    {
        private readonly IInscriptionService _inscriptionService;

        public InscriptionController(IInscriptionService inscriptionService)
        {
            _inscriptionService = inscriptionService;
        }


        public IActionResult Creer()
        {
            ChargerListesDeroulantes();
            return View(new InscriptionViewModel());
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Creer(InscriptionViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _inscriptionService.CreerInscription(
                        model.EtudiantMatricule,
                        model.AnneeScolaireCode,
                        model.ClasseCode,
                        model.Montant
                    );

                    TempData["SuccessMessage"] = "Inscription créée avec succès !";
                    return RedirectToAction("Index");
                }
                catch (System.Exception ex)
                {
                    ModelState.AddModelError("", $"Erreur : {ex.Message}");
                }
            }

            ChargerListesDeroulantes();
            return View(model);
        }


        public IActionResult Index()
        {
            var inscriptions = _inscriptionService.ObtenirToutesLesInscriptions();
            return View(inscriptions);
        }


        public IActionResult ParClasse(string classeCode)
        {
            ChargerListesDeroulantes(); 
            
            if (!string.IsNullOrEmpty(classeCode))
            {
                var inscriptions = _inscriptionService.ObtenirInscriptionsParClasse(classeCode);
                ViewBag.ClasseSelectionnee = classeCode;
                return View(inscriptions);
            }

            return View(new List<Inscription>());
        }


        public IActionResult Etudiants()
        {
            var etudiants = _inscriptionService.ObtenirTousLesEtudiants();
            return View(etudiants);
        }

        private void ChargerListesDeroulantes()
        {
            try
            {
                var etudiants = _inscriptionService.ObtenirTousLesEtudiants();
                var annees = _inscriptionService.ObtenirToutesLesAnneesScolaires();
                var classes = _inscriptionService.ObtenirToutesLesClasses();

                
                ViewBag.Etudiants = etudiants.Select(e => new SelectListItem
                {
                    Value = e.Matricule,
                    Text = $"{e.Nom} {e.Prenom} ({e.Matricule})"
                }).ToList();

                ViewBag.AnneesScolaires = annees.Select(a => new SelectListItem
                {
                    Value = a.Code,
                    Text = $"{a.Libelle} - {a.Status}"
                }).ToList();

                ViewBag.Classes = classes.Select(c => new SelectListItem
                {
                    Value = c.Code,
                    Text = c.Libelle
                }).ToList();
            }
            catch (System.Exception ex)
            {
                
                ViewBag.Etudiants = new List<SelectListItem>();
                ViewBag.AnneesScolaires = new List<SelectListItem>();
                ViewBag.Classes = new List<SelectListItem>();
                
                
                Console.WriteLine($"Erreur lors du chargement des listes: {ex.Message}");
            }
        }
    }
}