using Microsoft.AspNetCore.Identity;

namespace SmartLogistics.Models
{
    public enum UserType
    {
        Admin,
        DieuHanh,
        TaiXe,
        KeToan
    }

    public class AppUser : IdentityUser
    {
        public string? FullName { get; set; }
        public UserType UserType { get; set; }
    }
}
