using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PixelArt.Auth.Infra.Identity;
using PixelArt.Auth.Infra.Services;
using PixelArt.Core.DTO.Auth;

namespace PixelArt.Auth.API.Controllers
{
        [ApiController]
        [Route("auth")]
        public class AuthController : ControllerBase
        {
        private readonly UserManager<UserApplication> _userManager;
        private readonly SignInManager<UserApplication> _signInManager;
        private readonly TokenService _tokenService;

        public AuthController(
            UserManager<UserApplication> userManager,
            SignInManager<UserApplication> signInManager,
            TokenService tokenService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
        }

        //CADASTRO DE USUARIO
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest(new { message = "Email e Senha são obrigatórios" });

            var user = new UserApplication
            {
                UserName = dto.Name,
                Email = dto.Email
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
                return BadRequest(new { errors = result.Errors.Select(e => e.Description) });

            return Ok(new { message = "Usuário registrado com sucesso" });
        }

        //LOGIN DE USUARIO
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest(new { message = "Email e Senha são obrigatórios" });

            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user == null)
                return Unauthorized(new { message = "Email ou senha inválidos" });

            var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);

            if (!result.Succeeded)
                return Unauthorized(new { message = "Email ou senha inválidos" });


            var token = _tokenService.GenerateToken(user);

            return Ok(new LoginResponse { Token = token });
        }
    }
}