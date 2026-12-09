// model/POSIxoraSoftContext.cs
using System.Data.Entity;

namespace POSIxoraSoft.Model
{
    public class POSIxoraSoftContext : DbContext
    {
        public POSIxoraSoftContext() : base("name=POSIxoraSoftContext") { }

        public DbSet<Rol> Roles { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Evita que EF busque "ROLs" en plural (ya tienes [Table] explícito, pero es buena práctica)
            modelBuilder.Conventions.Remove<System.Data.Entity.ModelConfiguration.Conventions.PluralizingTableNameConvention>();
        }
    }
}