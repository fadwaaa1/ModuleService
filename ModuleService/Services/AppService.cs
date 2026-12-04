﻿using System.Collections.Generic;
using ModuleService.Entities;
using ModuleService.Repositories;

namespace ModuleService.Services
{
   
    public class AppService : IService
    {
        private readonly IDao _idao;
        private readonly IAService _iaService;

        public AppService(IDao idao, IAService iaService)
        {
            _idao = idao;
            _iaService = iaService;
        }

        public List<Niveau> GetAllNiveaux() => _idao.GetAllNiveaux();
        public Niveau GetNiveauById(long id) => _idao.GetNiveauById(id);

        public List<Cours> GetAllCours() => _idao.GetAllCours();
        public Cours GetCoursById(long id) => _idao.GetCoursById(id);
        public void AddCours(Cours cours, long idn) => _idao.AddCours(cours, idn);
        public void UpdateCours(Cours cours) => _idao.UpdateCours(cours);
        public void DeleteCours(long id) => _idao.DeleteCours(id);

        public List<Chapitre> GetAllChapitres(long idm) => _idao.GetAllChapitres(idm);
        public Chapitre GetChapitreById(long id) => _idao.GetChapitreById(id);
        public void AddChapitre(Chapitre chapitre, long idm) => _idao.AddChapitre(chapitre, idm);
        public void UpdateChapitre(Chapitre chapitre) => _idao.UpdateChapitre(chapitre);
        public void DeleteChapitre(long id) => _idao.DeleteChapitre(id);

        public List<Activites> GetAllActivites(long idc) => _idao.GetAllActivites(idc);
        public Activites GetActiviteById(long id) => _idao.GetActiviteById(id);
        public void AddActivite(Activites activite, long idc) => _idao.AddActivite(activite, idc);
        public void UpdateActivite(Activites activite) => _idao.UpdateActivite(activite);
        public void DeleteActivite(long id) => _idao.DeleteActivite(id);

        public List<Prerequis> GetAllPrerequis(long idc) => _idao.GetAllPrerequis(idc);
        public Prerequis GetPrerequisById(long id) => _idao.GetPrerequisById(id);
        public void AddPrerequis(Prerequis prerequis, long idc) => _idao.AddPrerequis(prerequis, idc);
        public void UpdatePrerequis(Prerequis prerequis) => _idao.UpdatePrerequis(prerequis);
        public void DeletePrerequis(long id) => _idao.DeletePrerequis(id);

        public async Task<string> GetChapiterContenu(string prompt)
        {
            return await _iaService.GetContenuGenereAsync(prompt);
        }
    }
}