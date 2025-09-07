using EF_CodeFirst_FluentAPI_Task2.Models.Base;

namespace EF_CodeFirst_FluentAPI_Task2.Models;
public class Category: BaseEntity
{
    public string Name { get; set; }
    
    // Navigation Property:
    public List<Book> Books { get; set; }

}
