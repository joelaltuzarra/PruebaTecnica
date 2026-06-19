using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PruebaTecnica.Application.DTOs;
using PruebaTecnica.Application.Queries;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PruebaTecnica.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IMediator _mediator;
        private readonly FluentValidation.IValidator<LoginRequestDto> _loginValidator;

        public AuthController(IConfiguration configuration, IMediator mediator, FluentValidation.IValidator<LoginRequestDto> loginValidator)
        {
            _configuration = configuration;
            _mediator = mediator;
            _loginValidator = loginValidator;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            var validationResult = await _loginValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
                return BadRequest(new { message = errors });
            }

            var user = await _mediator.Send(new ValidateUserCredentialsQuery
            {
                Username = request.Username,
                Password = request.Password
            });

            if (user != null)
            {
                var token = GenerateJwtToken(user.Id, user.Name, user.Role);
                return Ok(new { token = token, message = "Autenticación exitosa." });
            }

            return Unauthorized(new { message = "Usuario o contraseña incorrectos." });
        }

        [HttpPost("logout")]
        [Authorize]
        public IActionResult Logout()
        {
            // JWT is stateless, so 'logout' normally requires the client to delete the token.
            // A more advanced approach would be to blacklist the token in the DB or use Refresh Tokens.
            return Ok(new { message = "Cierre de sesión exitoso. El cliente debe eliminar el token." });
        }

        private string GenerateJwtToken(long userId, string username, string role)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var key = Encoding.ASCII.GetBytes(jwtSettings["Key"] ?? throw new InvalidOperationException("API KEY MISSING"));

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role)
            };

            var credentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2), // Token expires in 2 hours
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}