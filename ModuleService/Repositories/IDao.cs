﻿using System.Collections.Generic;
using ModuleService.Entities;

namespace ModuleService.Repositories
{
    public interface IDao
    {
        // --- Méthodes pour Cours ---
        public void AddCours(Cours cours, long idn);
        public void UpdateCours(Cours cours);
        public void DeleteCours(long id);
        public List<Cours> GetAllCours();
        public Cours GetCoursById(long id);

        // --- Méthodes pour Chapitre ---
        public List<Chapitre> GetAllChapitres(long idm);
        public Chapitre GetChapitreById(long id);
        public void AddChapitre(Chapitre chapitre, long idm);
        public void UpdateChapitre(Chapitre chapitre);
        public void DeleteChapitre(long id);

        // --- Méthodes pour Activites ---
        public List<Activites> GetAllActivites(long idc);
        public Activites GetActiviteById(long id);
        public void AddActivite(Activites activite, long idc);
        public void UpdateActivite(Activites activite);
        public void DeleteActivite(long id);

        // --- Méthodes pour Prerequis ---
        public List<Prerequis> GetAllPrerequis(long idc);
        public Prerequis GetPrerequisById(long id);
        public void AddPrerequis(Prerequis prerequis, long idc);
        public void UpdatePrerequis(Prerequis prerequis);
        public void DeletePrerequis(long id);

        // --- Méthodes pour Niveau ---
        public List<Niveau> GetAllNiveaux();
        public Niveau GetNiveauById(long id);
    }
}