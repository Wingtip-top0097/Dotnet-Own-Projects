using System.ComponentModel.DataAnnotations;

namespace WebApp_Health.ViewModel
{
    public class RegisterViewModel
    {
        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Compare(nameof(Password),ErrorMessage ="Password and ConfirmPassword should be match")]
        public string ConfirmPassword { get; set; }
    }
}
