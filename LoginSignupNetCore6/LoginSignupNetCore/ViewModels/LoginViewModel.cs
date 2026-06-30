using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace LoginSignupNetCore.ViewModels
{
    public class LoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Pasword { get; set; }
        [DisplayName("RememberMe")]
        public string RememberMe { get; set; }
    }
}
