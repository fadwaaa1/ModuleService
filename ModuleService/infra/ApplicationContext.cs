using Microsoft.EntityFrameworkCore;

namespace ModuleService.Infra
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
        {
        }

        public DbSet<Entities.Niveau> Niveaux { get; set; }
        public DbSet<Entities.Cours> Modules { get; set; }
        public DbSet<Entities.Chapitre> Chapitres { get; set; }
        public DbSet<Entities.Prerequis> Prerequis { get; set; }
        public DbSet<Entities.Activites> Activites { get; set; }
    }
}