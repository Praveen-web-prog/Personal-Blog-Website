using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Personal_Blog_Api1.Data;
using Personal_Blog_Api1.Models;
using Personal_Blog_Api1.Models.Entity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using PasswordVerificationResult = Microsoft.AspNetCore.Identity.PasswordVerificationResult;

namespace Personal_Blog_Api1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorizationController : ControllerBase
    {
        private ApplicationDbContext _dbcontext;
        private IConfiguration configuration;

        public AuthorizationController(ApplicationDbContext _dbcontext, IConfiguration configuration)
        {
            this._dbcontext = _dbcontext;
            this.configuration = configuration;
        }

        [HttpPost]
        [Route("Register")]
        public IActionResult Register(UserCredentialsDto UserCred)
        {
            Guid guid = Guid.NewGuid();

            // gonna hash the password 
            UserCredentialsEntity T_UserCredPass = new UserCredentialsEntity();
            string HashedPassword = new PasswordHasher<UserCredentialsEntity>()
                                 .HashPassword(T_UserCredPass, UserCred.Password);

            UserCredentialsEntity T_UserCred = new UserCredentialsEntity()
            { 
                Id = guid,
                UserName = UserCred.UserName,
                Password = HashedPassword
            };

            _dbcontext.userCredentialsEntities.Add(T_UserCred);
            _dbcontext.SaveChanges();

            return Ok("UserName and Password has been Registered successfully !");
        }

        [HttpPost]
        [Route("Login/{Id}")]
        public IActionResult Login(Guid Id ,UserCredentialsDto UserCred)
        {
            var T_UserCred = _dbcontext.userCredentialsEntities.FirstOrDefault(u => u.Id == Id);

            if(T_UserCred is null)
            {
                return BadRequest(" Incorrect UserName or Password");
            }

            if(new PasswordHasher<UserCredentialsEntity>().VerifyHashedPassword(T_UserCred, T_UserCred.Password, UserCred.Password)
                                           == PasswordVerificationResult.Failed)
            {
                return BadRequest(" Incorrect UserName or Password");
            }

            string Token = CreateToken(T_UserCred);

            return Ok(Token);
        }

        private string CreateToken(UserCredentialsEntity UserCred)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name,  UserCred.UserName),
                new Claim(ClaimTypes.NameIdentifier, UserCred.Id.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration.GetValue<string>("JsonWebToken:TokenKey")!));

            var cred = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);

            var tokenDescriptor = new JwtSecurityToken(
                 issuer: configuration.GetValue<string>("JsonWebToken:Issuer"),
                   audience: configuration.GetValue<string>("JsonWebToken:Audience"),
                   claims: claims,
                   expires: DateTime.UtcNow.AddDays(1),
                   signingCredentials: cred
                );

            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);

            // new and easy method - cng key 


        }
    }
}
