using Cinema_Assignment.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Cinema_Assignment.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class AuthTokenController : Controller
    {
        public IConfiguration configuration { get; set; }

        public AppDbContext db;

        public AuthTokenController(IConfiguration _configuration, AppDbContext _db)
        {
            this.configuration = _configuration;
            db = _db;
        }

        [HttpPost]
        public IActionResult GetToken([FromBody] CreateUserVM loginRequest)
        {
            var checkUser = db.UserTable.FirstOrDefault(u => u.Email == loginRequest.Email && u.Password == loginRequest.Password);

            if (checkUser != null)
            {
                // Version 2
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(this.configuration["Jwt:Key"]);
                var tokenDescripter = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new Claim[]
                    {
                    new Claim("userId", checkUser.UserId.ToString()),
                    new Claim ("Email",loginRequest.Email.ToString()),
                    new Claim ("Password",loginRequest.Password.ToString()),
                    new Claim ("UserName",checkUser.UserName.ToString()),
                    new Claim (ClaimTypes.Role, checkUser.Role)
                    }),
                    Expires = DateTime.UtcNow.AddMinutes(30),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                    Issuer = configuration["Jwt:Issuer"],
                    Audience = configuration["Jwt:Audience"]
                };
                var rawtoken = tokenHandler.CreateToken(tokenDescripter);
                var token = tokenHandler.WriteToken(rawtoken);

                db.TokenTable.Add(new Token
                {
                    Role = checkUser.Role,
                    Email = checkUser.Email,
                    Password = checkUser.Password,
                    ActivityTime = DateTime.UtcNow,
                    ActivityToken = token,
                    ActivityMessage = "Request Token",
                    AllowAccessDuration = "30 Minutes"
                });
                db.SaveChanges();
                return Ok(new TokenResult
                {
                    SuccessToken = "Bearer " + token,
                    TokenRole = checkUser.Role,
                    TokenValidTime = "30 Minutes"
                });

            }
            return Unauthorized("Invalid username or password.");
        }

        [HttpGet]
        public IActionResult GetActivityLog()
        {
            return Ok(db.TokenTable.ToList());
        }

        [HttpPost]
        public IActionResult CreateUser([FromBody] CreateUserVM createUserVM)
        {
            if (string.IsNullOrWhiteSpace(createUserVM.Email) || string.IsNullOrWhiteSpace(createUserVM.Password))
                return BadRequest("Email and Password are required.");

            var newUser = new Model.User
            {
                Email = createUserVM.Email,
                Password = createUserVM.Password,
                Role = "user",
                UserId = Guid.NewGuid().ToString(),
                UserName = createUserVM.Email.Split('@')[0],
                PhoneNumber = createUserVM.PhoneNumber // ✅ added
            };

            db.UserTable.Add(newUser);
            db.SaveChanges();

            return Ok(new
            {
                User = newUser,
                message = "Create User Success."
            });
        }

        [HttpGet]
        public IActionResult GetAllUsers()
        {
            var users = db.UserTable.Select(u => new
            {
                u.Id,
                u.UserId,
                u.UserName,
                u.Email,
                u.Role,
                u.PhoneNumber
            }).ToList();

            return Ok(users);
        }


        [HttpGet]
        public IActionResult GetUserById(int id)
        {
            var user = db.UserTable.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound(new { message = "User not found." });

            return Ok(user);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var user = db.UserTable.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound(new { message = "User not found." });

            db.UserTable.Remove(user);
            db.SaveChanges();
            return Ok(new { message = "User deleted successfully." });
        }

        [Authorize(Roles = "user")]
        [HttpGet]
        public IActionResult GetUserProfile()
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == "userId")?.Value;
            if (userId == null)
                return Unauthorized();

            var user = db.UserTable.FirstOrDefault(u => u.UserId == userId);
            if (user == null)
                return NotFound(new { message = "User not found" });

            return Ok(new
            {
                user.UserId,
                user.Email,
                user.UserName,
                user.PhoneNumber,
                user.Role
            });
        }

        [Authorize(Roles = "user")]
        [HttpPut]
        public IActionResult UpdateUserProfile([FromBody] UpdateProfileVM model)
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == "userId")?.Value;
            if (userId == null)
                return Unauthorized();

            var user = db.UserTable.FirstOrDefault(u => u.UserId == userId);
            if (user == null)
                return NotFound(new { message = "User not found" });

            if (string.IsNullOrWhiteSpace(model.UserName))
                return BadRequest(new { message = "Username cannot be empty" });

            user.UserName = model.UserName;
            user.PhoneNumber = model.PhoneNumber;

            db.SaveChanges();

            return Ok(new { message = "Profile updated successfully" });
        }
    }
}

