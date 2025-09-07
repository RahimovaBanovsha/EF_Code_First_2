using EF_CodeFirst_FluentAPI_Task2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EF_CodeFirst_FluentAPI_Task2.Configurations;
public class AuthorConfiguration : IEntityTypeConfiguration<Author>
{
    public void Configure(EntityTypeBuilder<Author> builder)
    {
        builder.Property(x => x.FirstName)
               .IsRequired()
               .HasMaxLength(100);
        builder.Property(x => x.LastName)
               .IsRequired()
               .HasMaxLength(100);

    }
}
