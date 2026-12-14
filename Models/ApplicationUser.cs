using Microsoft.AspNetCore.Identity;

namespace aspnetWebApp.Models;

public class ApplicationUser : IdentityUser
{
    public string DisplayName {get; set; } = "";
    public string City {get; set; } = "";
    public string Speciality {get; set; } = "";
    public string About {get; set; } = "";
}