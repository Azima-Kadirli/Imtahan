using Microsoft.AspNetCore.Identity;

namespace Imtahan.Models
{
    public class AppUser:IdentityUser
    {
        public string FullName { get; set; }
    }
}
