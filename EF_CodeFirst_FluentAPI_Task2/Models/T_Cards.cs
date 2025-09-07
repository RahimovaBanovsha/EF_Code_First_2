using EF_CodeFirst_FluentAPI_Task2.Models.Base;

namespace EF_CodeFirst_FluentAPI_Task2.Models;
public class T_Cards:BaseEntity
{
    public DateTime? DateIn { get; set; } // DateIn null ola da biler, olmaya da biler(eger kitab hele qaytarilmayibsa --> null)
    public DateTime DateOut { get; set; } // DateOut null ola bilmez!

    // FK: 
    public int LibId { get; set; }
    public int TeacherId { get; set; }
    public int BookId { get; set; }

    // Navigation Property:
    public Lib Lib { get; set; }
    public Teacher Teacher { get; set; }
    public Book Book { get; set; }

}
