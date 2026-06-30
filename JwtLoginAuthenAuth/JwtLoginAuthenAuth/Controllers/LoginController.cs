using JwtLoginAuthenAuth.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace JwtLoginAuthenAuth.Controllers
{
	// learn from https://www.c-sharpcorner.com/article/jwt-token-creation-authentication-and-authorization-in-asp-net-core-6-0-with-po/

	[Route("api/[controller]")]
	[ApiController]
	public class LoginController : ControllerBase
	{
		private readonly IConfiguration _config;
		public LoginController(IConfiguration config)
		{
			_config = config;
		}

		[AllowAnonymous]
		[HttpPost]
		public ActionResult Login([FromBody] UserLogin userLogin)
		{
			var user = Authenticate(userLogin);
			if (user!=null)
			{
				var token = GenerateToken(user);
				return Ok(token);
			}
			return NotFound("user not found");
		}
		// to generate the token
		private string GenerateToken(UserModel user)
		{
			var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
			var credentials=new SigningCredentials(securityKey,SecurityAlgorithms.HmacSha256);
			var claims = new[]
			{
				new Claim(ClaimTypes.NameIdentifier,user.Username),
				new Claim(ClaimTypes.Role,user.Role)
			};
			var token = new JwtSecurityToken(_config["Jwt:Issuer"], _config["Jwt:Audience"], claims, expires: DateTime.Now.AddMinutes(15), signingCredentials: credentials);
			return new JwtSecurityTokenHandler().WriteToken(token);

		}

		//to Authenticate user
		private UserModel Authenticate(UserLogin userLogin)
		{
			var currentUser = UserConstants.Users.FirstOrDefault(x => x.Username.ToLower() == userLogin.Username.ToLower() && x.Password == userLogin.Password);
			if (currentUser != null)
				return currentUser;
			return null;
		}
	}
}
