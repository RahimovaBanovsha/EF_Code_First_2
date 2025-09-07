using EF_CodeFirst_FluentAPI_Task2.Models.Base;

namespace EF_CodeFirst_FluentAPI_Task2.Models;
public class Faculty:BaseEntity
{
    public string Name { get; set; }

    // Navigation Property:
    public List<Group> Groups { get; set; }

}
