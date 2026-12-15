// model/POSIxoraSoftContext.cs
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
namespace POSIxoraSoft.Model
{   
    public class POSIxoraSoftContext : DbContext
    {
        public POSIxoraSoftContext() : base("name=firebird-POSIxoraSoft-db") { }
        public DbSet<Rol> Roles { get; set; }
        static POSIxoraSoftContext()
        {
            // BD existente: evita que EF(entity framework) intente crear/migrar el esquema
            Database.SetInitializer<POSIxoraSoftContext>(null);
        }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Evita que EF pluralice nombres de tabla (ya usas [Table] explícito)
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
        }
    }
}