namespace BackEnd.Controllers;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using BackEnd.Data;
using BackEnd.DTOs;
using BackEnd.Models;
using global::BackEnd.Data;
using global::BackEnd.DTOs;
using global::BackEnd.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Google.Apis.Auth;




[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
	private readonly AppDbContext _context;

	private readonly IConfiguration _configuration;

	public AuthController(AppDbContext context, IConfiguration configuration)
	{
		_context = context;
		_configuration = configuration;
	}


	[HttpPost("register")]
	public async Task<IActionResult> Register(RegisterDto dto)
	{
		if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
			return BadRequest("Email already exists");

		var user = new User
		{
			FullName = dto.FullName,
			Email = dto.Email,
			PasswordHash = HashPassword(dto.Password)
		};

		_context.Users.Add(user);
		await _context.SaveChangesAsync();

		return Ok("User created successfully");
	}

	[HttpPost("login")]
	public async Task<IActionResult> Login(LoginDto dto)
	{
		var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

		if (user == null)
			return Unauthorized("Invalid email or password");

		if (user.PasswordHash != HashPassword(dto.Password))
			return Unauthorized("Invalid email or password");

		var token = GenerateToken(user);
		return Ok(new { token });
	}

	[HttpPost("google")]
	public async Task<IActionResult> GoogleLogin(GoogleLoginDto dto)
	{
		var settings = new GoogleJsonWebSignature.ValidationSettings()
		{
			Audience = new List<string> { _configuration["GoogleAuth:ClientId"] }
		};

		var payload = await GoogleJsonWebSignature.ValidateAsync(dto.IdToken, settings);

		var email = payload.Email;
		var name = payload.Name;

		var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

		if (user == null)
		{
			user = new User
			{
				FullName = name,
				Email = email,
				PasswordHash = "GOOGLE"
			};

			_context.Users.Add(user);
			await _context.SaveChangesAsync();
		}

		var token = GenerateToken(user);
		return Ok(new { token });
	}


	private string GenerateToken(User user)
	{
		var jwtSettings = _configuration.GetSection("Jwt");

		var claims = new[]
		{
		new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
		new Claim(ClaimTypes.Email, user.Email)
	};

		var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
		var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

		var token = new JwtSecurityToken(
			issuer: jwtSettings["Issuer"],
			audience: jwtSettings["Audience"],
			claims: claims,
			expires: DateTime.Now.AddMinutes(double.Parse(jwtSettings["DurationInMinutes"])),
			signingCredentials: creds
		);

		return new JwtSecurityTokenHandler().WriteToken(token);
	}


	private string HashPassword(string password)
	{
		using var sha256 = SHA256.Create();
		var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
		return Convert.ToBase64String(bytes);
	}
}

//[Authorize]
//public class TestController : ControllerBase
//{
//	[HttpGet("test")]
//	public IActionResult Test()
//	{
//		return Ok("You are authorized!");
//	}
//}
