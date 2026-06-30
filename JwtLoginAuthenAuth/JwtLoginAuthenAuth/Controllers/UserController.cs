using JwtLoginAuthenAuth.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JwtLoginAuthenAuth.Controllers
{
	
	[Route("api/[controller]")]
	[ApiController]
	public class UserController : ControllerBase
	{

		[HttpGet]
		[Route("Admins")]
		[Authorize(Roles ="Admin")]
		public  ActionResult AdminEndPoint()
		{
			var currentUser=GetCurrntUser();
			return Ok($"Hi you are an {currentUser.Role}");

		}
		private UserModel GetCurrntUser()
		{
			var identity=HttpContext.User.Identity as ClaimsIdentity;
			if (identity!=null)
			{
				var userClaims = identity.Claims;
				return new UserModel()
				{
					Username = userClaims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value,
				Role=userClaims.FirstOrDefault(x=>x.Type==ClaimTypes.Role)?.Value
				};
			}
			return new UserModel();
		}
	}
}
