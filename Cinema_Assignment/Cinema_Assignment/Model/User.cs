using System.ComponentModel.DataAnnotations;

namespace Cinema_Assignment.Model
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string Role { get; set; }

        public string UserId { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string UserName { get; set; }
        public string? PhoneNumber { get; set; }
    }

    public class CreateUserVM
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string? PhoneNumber { get; set; }
    }

    public class UpdateProfileVM
    {
        public string UserName { get; set; }
        public string PhoneNumber { get; set; }
    }
}