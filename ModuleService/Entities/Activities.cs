namespace ModuleService.Entities
{
    public class Activites
    {
        long id;
        string nom;
        string description;
        string type;
        string contenu;

        Chapitre chapitre;

        public long Id { get => id; set => id = value; }
        public string Nom { get => nom; set => nom = value; }
        public string Description { get => description; set => description = value; }
        public string Type { get => type; set => type = value; }
        public string Contenu { get => contenu; set => contenu = value; }
        public Chapitre Chapitre { get => chapitre; set => chapitre = value; }
    }
}