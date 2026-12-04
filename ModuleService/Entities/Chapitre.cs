﻿using System.Collections.Generic; // Ajouté pour List<>

namespace ModuleService.Entities
{
    public class Chapitre
    {
        long id;
        string nom;
        string description;
        string contenu;
        Cours? cours; // Ajouté pour la relation avec le Cours parent
        List<Activites>? activites;
        List<Prerequis>? prerequis;

        public long Id { get => id; set => id = value; }
        public string Nom { get => nom; set => nom = value; }
        public string Description { get => description; set => description = value; }
        public Cours? Cours { get => cours; set => cours = value; } // Ajouté
        public List<Activites>? Activites { get => activites; set => activites = value; }
        public List<Prerequis>? Prerequis { get => prerequis; set => prerequis = value; }
        public string Contenu { get => contenu; set => contenu = value; }
    }
}