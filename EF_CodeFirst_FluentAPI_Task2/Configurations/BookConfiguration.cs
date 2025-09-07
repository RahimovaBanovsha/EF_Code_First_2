using EF_CodeFirst_FluentAPI_Task2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EF_CodeFirst_FluentAPI_Task2.Configurations;
public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.Property(x => x.Name)
               .IsRequired()
               .HasMaxLength(200);
        builder.Property(x => x.Comment)
               .HasMaxLength(500);

        builder.HasOne<Author>()
               .WithMany()
               .HasForeignKey(x => x.AuthorId);
        builder.HasOne<Category>()
               .WithMany()
               .HasForeignKey(x => x.CategoryId);
        builder.HasOne<Press>()
               .WithMany()
               .HasForeignKey(x => x.PressId);
        builder.HasOne<Theme>()
               .WithMany()
               .HasForeignKey(x => x.ThemeId);

    }
}
