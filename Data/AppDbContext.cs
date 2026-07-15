using EmpleadosApp.Data;
using EmpleadosApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EmpleadosApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        // Cada DbSet se convierte en una tabla de la base de datos
        public DbSet<Empleado> Empleados { get; set; }
    }
}
