using Microsoft.EntityFrameworkCore;

namespace GYM_API.Repository;

public class GYMContext(DbContextOptions<GYMContext> option) : DbContext(option)
{
    public virtual DbSet<Model.User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder builder) 
    {
        builder.ApplyConfigurationsFromAssembly(typeof(GYMContext).Assembly);
    }
}
