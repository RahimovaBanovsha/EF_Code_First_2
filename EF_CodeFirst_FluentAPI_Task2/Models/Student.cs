using EF_CodeFirst_FluentAPI_Task2.Models.Base;

namespace EF_CodeFirst_FluentAPI_Task2.Models;
public class Student:BaseEntity
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int Term { get; set; }

    // FK:
    public int GroupId { get; set; }

    // Navigation Property:
    public Group Group { get; set; }
    public List<S_Cards> S_Cards { get; set; }

}