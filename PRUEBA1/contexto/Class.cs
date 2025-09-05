using Microsoft.EntityFrameworkCore;
using PRUEBA1.Modulos;

namespace PRUEBA1.contexto
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {

        }
        public DbSet<Person> Personas { get; set; }   ///con el get set llamo los atributos que definimos
    }
}
