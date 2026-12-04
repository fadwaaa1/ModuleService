﻿using System.Collections.Generic; // Ajouté pour List<>

namespace ModuleService.Entities
{
    public class Niveau
    {
        long id;
        string nom;
        string description;

        List<Cours> cours;

        public long Id { get => id; set => id = value; }
        public string Nom { get => nom; set => nom = value; }
        public string Description { get => description; set => description = value; }
        public List<Cours> Cours { get => cours; set => cours = value; }
    }
}