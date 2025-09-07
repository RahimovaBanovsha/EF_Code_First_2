using EF_CodeFirst_FluentAPI_Task2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EF_CodeFirst_FluentAPI_Task2.Configurations;
public class T_Cards_Configuration : IEntityTypeConfiguration<T_Cards>
{
    public void Configure(EntityTypeBuilder<T_Cards> builder)
    {
        builder.Property(x => x.DateOut)
               .IsRequired();
        builder.Property(x => x.DateIn)
               .IsRequired(false);

        builder.HasOne<Teacher>()
               .WithMany()
               .HasForeignKey(x => x.TeacherId);
        builder.HasOne<Lib>()
               .WithMany()
               .HasForeignKey(x => x.LibId);
        builder.HasOne<Book>()
               .WithMany()
               .HasForeignKey(x => x.BookId);

    }
}