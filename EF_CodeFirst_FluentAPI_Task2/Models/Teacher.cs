using EF_CodeFirst_FluentAPI_Task2.Models.Base;

namespace EF_CodeFirst_FluentAPI_Task2.Models;
public class Teacher: BaseEntity
{
    public string FirstName { get; set; }
    public string LastName { get; set; }

    // FK:
    public int DepartmentId { get; set; }

    // Navigation Property:
    public Department Department { get; set; }
    public List<T_Cards> T_Cards { get; set; }

}
