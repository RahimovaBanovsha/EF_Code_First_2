using EF_CodeFirst_FluentAPI_Task2.Models;
using Microsoft.EntityFrameworkCore;

namespace EF_CodeFirst_FluentAPI_Task2.Configurations;
public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Category> builder)
    {
        builder.Property(x => x.Name)
               .IsRequired()
               .HasMaxLength(100);

    }
}
