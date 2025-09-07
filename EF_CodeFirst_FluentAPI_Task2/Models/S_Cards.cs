using EF_CodeFirst_FluentAPI_Task2.Models.Base;
namespace EF_CodeFirst_FluentAPI_Task2.Models;
public class S_Cards:BaseEntity
{
    public DateTime DateIn { get; set; }
    public DateTime DateOut { get; set; }
    
    // FK:
    public int LibId { get; set; }
    public int StudentId { get; set; }
    public int BookId { get; set; }

    // Navigation Property:
    public Lib Lib { get; set; }
    public Student Student { get; set; }
    public Book Book { get; set; }

}
