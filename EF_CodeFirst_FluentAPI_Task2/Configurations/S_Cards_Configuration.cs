using EF_CodeFirst_FluentAPI_Task2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EF_CodeFirst_FluentAPI_Task2.Configurations;
public class S_Cards_Configuration : IEntityTypeConfiguration<S_Cards>
{
    public void Configure(EntityTypeBuilder<S_Cards> builder)
    {
        builder.Property(x => x.DateOut)
               .IsRequired(); // --> Null ola bilmez
        builder.Property(x => x.DateIn)
               .IsRequired(false); // --> Nullable, yeni null ola biler

        builder.HasOne<Book>()
               .WithMany()
               .HasForeignKey(x => x.BookId);
        builder.HasOne<Lib>()
               .WithMany()
               .HasForeignKey(x => x.LibId);
        builder.HasOne<Student>()
               .WithMany()
               .HasForeignKey(x => x.StudentId);

    }
}
