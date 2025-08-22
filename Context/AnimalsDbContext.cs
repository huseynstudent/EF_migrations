using EF_1.Entity;
using Microsoft.EntityFrameworkCore;
namespace EF_1.Context;

internal class AnimalsDbContext: DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Data Source=DESKTOP-5566K3T;Initial Catalog=Animals;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
        base.OnConfiguring(optionsBuilder);
    }
    public DbSet<Dog> Dogs { get; set; }
    public DbSet<Cat> Cats { get; set; }
    public DbSet<Parrot> Parrots { get; set; }
    public DbSet<Horse> Horsess { get; set; }
    public DbSet<Hamster> Hamsters { get; set; }
}
