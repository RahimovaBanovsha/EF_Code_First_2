using EF_CodeFirst_FluentAPI_Task2.Models.Base;

namespace EF_CodeFirst_FluentAPI_Task2.Models;
public class Lib:BaseEntity
{
    public string FirstName { get; set; }
    public string LastName { get; set; }

    // Navigation Property:

    public List<S_Cards> S_Cards { get; set; }
    public List<T_Cards> T_Cards { get; set; }

}
