using EF_CodeFirst_FluentAPI_Task2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EF_CodeFirst_FluentAPI_Task2.Configurations;
public class GroupConfiguration : IEntityTypeConfiguration<Group>
{
    public void Configure(EntityTypeBuilder<Group> builder)
    {
        builder.Property(x => x.Name)
               .IsRequired()
               .HasMaxLength(50);

        builder.HasOne<Faculty>()
               .WithMany()
               .HasForeignKey(x=>x.FacultyId);

    }
}
