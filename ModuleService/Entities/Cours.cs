﻿using System.Collections.Generic; // Ajouté pour List<>
using System.ComponentModel.DataAnnotations.Schema;

namespace ModuleService.Entities
{
    [Table("Cours")]
    public class Cours
    {
        long id;
        string nom;
        string description;
        long idModule;
        Niveau niveau;
        List<Chapitre> chapitres;

        public long Id { get => id; set => id = value; }
        public string Nom { get => nom; set => nom = value; }
        public string Description { get => description; set => description = value; }
        public long IdModule { get => idModule; set => idModule = value; }
        public List<Chapitre> Chapitres { get => chapitres; set => chapitres = value; }
        public Niveau Niveau { get => niveau; set => niveau = value; }
    }
}
