using System.ComponentModel.DataAnnotations;

namespace Cars.web.Models
{
    public class Loginview
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }

        public bool RememberMe { get; set; }
    }
}
