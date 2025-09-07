using EF_CodeFirst_FluentAPI_Task2.Models.Base;

namespace EF_CodeFirst_FluentAPI_Task2.Models;
public class Group: BaseEntity
{
    public string Name { get; set; }

    // FK:
    public int FacultyId { get; set; }

    // Navigation Property:
    public Faculty Faculty { get; set; }
    public List<Student> Students { get; set; }
}
