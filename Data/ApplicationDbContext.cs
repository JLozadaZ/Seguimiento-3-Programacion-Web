using Microsoft.EntityFrameworkCore;
using Tienda.Models;

namespace Tienda.Data;
 
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Persona> Personas { get; set; }
}