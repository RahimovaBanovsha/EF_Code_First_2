using EF_CodeFirst_FluentAPI_Task2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EF_CodeFirst_FluentAPI_Task2.Configurations;
public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
{
    public void Configure(EntityTypeBuilder<Teacher> builder)
    {
        builder.Property(x => x.FirstName)
               .IsRequired()
               .HasMaxLength(100);
        builder.Property(x => x.LastName)
               .IsRequired()
               .HasMaxLength(100);
        builder.HasOne<Department>()
               .WithMany()
               .HasForeignKey(x => x.DepartmentId);

    }
}
