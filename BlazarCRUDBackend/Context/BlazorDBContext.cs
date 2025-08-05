using BlazarCRUDModel;
using Microsoft.EntityFrameworkCore;

namespace BlazarCRUDBackend.Context
{
    public class BlazorDBContext:DbContext
    {
        public BlazorDBContext(DbContextOptions<BlazorDBContext> options):base(options) { }
        public DbSet<Student> Students { get; set; }
    }
}
