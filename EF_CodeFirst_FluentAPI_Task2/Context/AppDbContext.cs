using EF_CodeFirst_FluentAPI_Task2.Configurations;
using EF_CodeFirst_FluentAPI_Task2.Models;
using Microsoft.EntityFrameworkCore;

namespace EF_CodeFirst_FluentAPI_Task2.Context;
public class AppDbContext:DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Data Source=DESKTOP-62EVTTD\\SQLEXPRESS;Initial Catalog=LibraryConfigurationDB;Integrated Security=True;Connect Timeout=30;");
        base.OnConfiguring(optionsBuilder);
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration<Author>(new AuthorConfiguration());
        modelBuilder.ApplyConfiguration<Book>(new BookConfiguration());
        modelBuilder.ApplyConfiguration<Category>(new CategoryConfiguration());
        modelBuilder.ApplyConfiguration<Department>(new DepartmentConfiguration());
        modelBuilder.ApplyConfiguration<Faculty>(new FacultyConfiguration());
        modelBuilder.ApplyConfiguration<Group>(new GroupConfiguration());
        modelBuilder.ApplyConfiguration<Lib>(new LibConfiguration());
        modelBuilder.ApplyConfiguration<Press>(new PressConfiguration());
        modelBuilder.ApplyConfiguration<S_Cards>(new S_Cards_Configuration());
        modelBuilder.ApplyConfiguration<Student>(new StudentConfiguration());
        modelBuilder.ApplyConfiguration<T_Cards>(new T_Cards_Configuration());
        modelBuilder.ApplyConfiguration<Teacher>(new TeacherConfiguration());
        modelBuilder.ApplyConfiguration<Theme>(new ThemeConfiguration());
        base.OnModelCreating(modelBuilder);

    }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Faculty> Faculties { get; set; }
    public DbSet<Lib> Libraries { get; set; }
    public DbSet<Group> Groups { get; set; }
    public DbSet<Press> Press { get; set; }
    public DbSet<Teacher> Teachers { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<T_Cards> T_Cards { get; set; }
    public DbSet<S_Cards> S_Cards { get; set; }
    public DbSet<Theme> Themes { get; set; }
}
