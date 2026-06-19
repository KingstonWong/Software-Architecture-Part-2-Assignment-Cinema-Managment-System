using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;

namespace Cinema_Assignment.Model
{
    public class Token
    {
        [Key]
        public int Id { get; set; }
        public string Role { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateTime ActivityTime { get; set; }
        public string ActivityMessage { get; set; }
        public string ActivityToken { get; set; }
        public string AllowAccessDuration { get; set; }
    }

    public class TokenResult
    {
        public string SuccessToken { get; set; }
        public string TokenRole { get; set; }
        public string TokenValidTime { get; set; }
    }
}
