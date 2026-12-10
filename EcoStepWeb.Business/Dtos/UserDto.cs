using EcoStepWeb.Data.Enumerations;

namespace EcoStepWeb.Business.DTOs;

public class UserDto
{
    public int Id { get; set; }
    
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public DateTime RegistrationDate { get; set; }
    
    public int TotalEcoPoints { get; set; }

    public UserRole UserRole { get; set; }
}
