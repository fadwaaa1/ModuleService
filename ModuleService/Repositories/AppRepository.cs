﻿using System;
using System.Collections.Generic;
using System.Linq; // Nécessaire pour .ToList() et .FirstOrDefault()
using ModuleService.Entities;
using ModuleService.Infra; // Assurez-vous que c'est le bon namespace pour ApplicationContext

namespace ModuleService.Repositories
{
    public class AppRepository : IDao
    {
        // 1. Déclaration du DbContext pour accéder à la base de données
        private readonly ApplicationContext _context;

        // 2. Constructeur pour l'Injection de Dépendances
        public AppRepository(ApplicationContext context)
        {
            _context = context;
        }

        // ==========================================
        // --- Cours ---
        // ==========================================
        public void AddCours(Cours cours, long idn)
        {
            // Note : Si idn correspond à l'ID du Niveau, vous devrez peut-être lier le cours au niveau ici.
            // Par exemple : cours.Niveau = _context.Niveaux.Find(idn);
            _context.Modules.Add(cours);
            _context.SaveChanges();
        }

        public void UpdateCours(Cours cours)
        {
            _context.Modules.Update(cours);
            _context.SaveChanges();
        }

        public void DeleteCours(long id)
        {
            var cours = _context.Modules.FirstOrDefault(m => m.Id == id);
            if (cours != null)
            {
                _context.Modules.Remove(cours);
                _context.SaveChanges();
            }
        }

        public List<Cours> GetAllCours()
        {
            return _context.Modules.ToList();
        }

        public Cours GetCoursById(long id)
        {
            return _context.Modules.FirstOrDefault(m => m.Id == id);
        }

        // ==========================================
        // --- Chapitre ---
        // ==========================================
        public List<Chapitre> GetAllChapitres(long idm)
        {
            // On récupère les chapitres liés à un cours spécifique (idm)
            return _context.Chapitres.Where(c => c.Cours.Id == idm).ToList();
        }

        public Chapitre GetChapitreById(long id)
        {
            return _context.Chapitres.FirstOrDefault(c => c.Id == id);
        }

        public void AddChapitre(Chapitre chapitre, long idm)
        {
            // On lie le chapitre au cours parent avant de l'ajouter
            var cours = _context.Modules.FirstOrDefault(m => m.Id == idm);
            if (cours != null)
            {
                chapitre.Cours = cours; // Assurez-vous que l'entité Chapitre a une propriété Cours
            }
            _context.Chapitres.Add(chapitre);
            _context.SaveChanges();
        }

        public void UpdateChapitre(Chapitre chapitre)
        {
            _context.Chapitres.Update(chapitre);
            _context.SaveChanges();
        }

        public void DeleteChapitre(long id)
        {
            var chapitre = _context.Chapitres.FirstOrDefault(c => c.Id == id);
            if (chapitre != null)
            {
                _context.Chapitres.Remove(chapitre);
                _context.SaveChanges();
            }
        }

        // ==========================================
        // --- Activites ---
        // ==========================================
        public List<Activites> GetAllActivites(long idc)
        {
            // On récupère les activités liées à un chapitre spécifique (idc)
            return _context.Activites.Where(a => a.Chapitre.Id == idc).ToList();
        }

        public Activites GetActiviteById(long id)
        {
            return _context.Activites.FirstOrDefault(a => a.Id == id);
        }

        public void AddActivite(Activites activite, long idc)
        {
            var chapitre = _context.Chapitres.FirstOrDefault(c => c.Id == idc);
            if (chapitre != null)
            {
                activite.Chapitre = chapitre;
            }
            _context.Activites.Add(activite);
            _context.SaveChanges();
        }

        public void UpdateActivite(Activites activite)
        {
            _context.Activites.Update(activite);
            _context.SaveChanges();
        }

        public void DeleteActivite(long id)
        {
            var activite = _context.Activites.FirstOrDefault(a => a.Id == id);
            if (activite != null)
            {
                _context.Activites.Remove(activite);
                _context.SaveChanges();
            }
        }

        // ==========================================
        // --- Prerequis ---
        // ==========================================
        public List<Prerequis> GetAllPrerequis(long idc)
        {
            // On récupère les prérequis liés à un chapitre spécifique (idc)
            return _context.Prerequis.Where(p => p.Chapitre.Id == idc).ToList();
        }

        public Prerequis GetPrerequisById(long id)
        {
            return _context.Prerequis.FirstOrDefault(p => p.Id == id);
        }

        public void AddPrerequis(Prerequis prerequis, long idc)
        {
            var chapitre = _context.Chapitres.FirstOrDefault(c => c.Id == idc);
            if (chapitre != null)
            {
                prerequis.Chapitre = chapitre;
            }
            _context.Prerequis.Add(prerequis);
            _context.SaveChanges();
        }

        public void UpdatePrerequis(Prerequis prerequis)
        {
            _context.Prerequis.Update(prerequis);
            _context.SaveChanges();
        }

        public void DeletePrerequis(long id)
        {
            var prerequis = _context.Prerequis.FirstOrDefault(p => p.Id == id);
            if (prerequis != null)
            {
                _context.Prerequis.Remove(prerequis);
                _context.SaveChanges();
            }
        }

        // ==========================================
        // --- Niveau ---
        // ==========================================
        public List<Niveau> GetAllNiveaux()
        {
            return _context.Niveaux.ToList();
        }

        public Niveau GetNiveauById(long id)
        {
            return _context.Niveaux.FirstOrDefault(n => n.Id == id);
        }
    }
}
