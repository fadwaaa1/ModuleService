﻿using System.Collections.Generic;
using ModuleService.Entities;

namespace ModuleService.Services
{
    public interface IService
    {
        // --- Méthodes pour Niveau ---
        List<Niveau> GetAllNiveaux();
        Niveau GetNiveauById(long id);

        // --- Méthodes pour Cours ---
        List<Cours> GetAllCours();
        Cours GetCoursById(long id);
        void AddCours(Cours cours, long idn);
        void UpdateCours(Cours cours);
        void DeleteCours(long id);

        // --- Méthodes pour Chapitre ---
        List<Chapitre> GetAllChapitres(long idm);
        Chapitre GetChapitreById(long id);
        void AddChapitre(Chapitre chapitre, long idm);
        void UpdateChapitre(Chapitre chapitre);
        void DeleteChapitre(long id);

        // --- Méthodes pour Activites ---
        List<Activites> GetAllActivites(long idc);
        Activites GetActiviteById(long id);
        void AddActivite(Activites activite, long idc);
        void UpdateActivite(Activites activite);
        void DeleteActivite(long id);

        // --- Méthodes pour Prerequis ---
        List<Prerequis> GetAllPrerequis(long idc);
        Prerequis GetPrerequisById(long id);
        void AddPrerequis(Prerequis prerequis, long idc);
        void UpdatePrerequis(Prerequis prerequis);
        void DeletePrerequis(long id);

        // --- Méthode pour le service IA ---
        Task<string> GetChapiterContenu(string prompt);
    }
}