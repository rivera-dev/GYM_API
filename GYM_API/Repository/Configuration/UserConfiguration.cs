using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYM_API.Repository.Configuration;

public class UserConfiguration : IEntityTypeConfiguration<Model.User>
{
    public void Configure(EntityTypeBuilder<Model.User> builder)
    {
        builder.ToTable("Users", "dbo").HasKey(e => e.Id);
        builder.Property(u => u.Id).HasColumnName("UserId");

        builder.Property(u => u.Name).IsRequired().HasMaxLength(200);
        builder.Property(u => u.Mail).IsRequired().HasMaxLength(50);
        builder.Property(u => u.Password).IsRequired().HasMaxLength(100);
        builder.Property(u => u.Active).IsRequired();
    }
}
