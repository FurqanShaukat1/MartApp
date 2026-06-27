
using System.ComponentModel.DataAnnotations;

namespace MMS.ViewModels
{
    public class SignupViewModel
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public string Phone { get; set; }

        public string Address { get; set; }
    }
}