namespace ModuleService.Entities
{
    public class Prerequis
    {
        long id;
        string nom;
        string description;
        Chapitre chapitre;
        string contenu;

        public long Id { get => id; set => id = value; }
        public string Nom { get => nom; set => nom = value; }
        public string Description { get => description; set => description = value; }
        public Chapitre Chapitre { get => chapitre; set => chapitre = value; }
        public string Contenu { get => contenu; set => contenu = value; }
    }
}