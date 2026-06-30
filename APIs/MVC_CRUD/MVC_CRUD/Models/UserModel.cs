using System.ComponentModel.DataAnnotations;

namespace MVC_CRUD.Models
{
    public class UserModel
    {
        [Key]
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public string? Mobile { get; set; }
        public string? UserType { get; set; }
    }
}
