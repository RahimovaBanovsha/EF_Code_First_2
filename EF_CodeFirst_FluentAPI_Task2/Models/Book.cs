using EF_CodeFirst_FluentAPI_Task2.Models.Base;

namespace EF_CodeFirst_FluentAPI_Task2.Models;
public class Book:BaseEntity
{
    public string Name { get; set; }
    public int Pages { get; set; }
    public int PressYear { get; set; }
    public string? Comment { get; set; }
    public int Quantity { get; set; }

    // FK:

    public int ThemeId { get; set; }
    public int CategoryId { get; set; }
    public int AuthorId { get; set; }
    public int PressId { get; set; }

    // Navigation Property:

    public Theme Theme { get; set; }
    public Category Category { get; set; }
    public Author Author { get; set; }
    public Press Press { get; set; }
    public List<S_Cards> S_Cards { get; set; }
    public List<T_Cards> T_Cards { get; set; }

}