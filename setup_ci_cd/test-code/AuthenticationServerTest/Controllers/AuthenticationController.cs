using AuthenticationServerTest.models;
using AuthenticationServerTest.models.Requests;
using AuthenticationServerTest.models.Responses;
using AuthenticationServerTest.Services.Authenticator;
using AuthenticationServerTest.Services.PasswordHashers;
using AuthenticationServerTest.Services.RefreshTokenRepository;
using AuthenticationServerTest.Services.TokenGenerators;
using AuthenticationServerTest.Services.TokenValidators;
using AuthenticationServerTest.Services.UserRepositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System;
using System.Diagnostics;

namespace AuthenticationServerTest.Controllers
{
    public class AuthenticationController : Controller
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly Authenticator _authenticator;

        public AuthenticationController(IUserRepository userRepository, IPasswordHasher passwordHasher, IRefreshTokenRepository refreshTokenRepository, RefreshTokenValidator tokenValidator, Authenticator authenticator)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _refreshTokenRepository = refreshTokenRepository;
            _tokenValidator = tokenValidator;
            _authenticator = authenticator;
        }

        private readonly RefreshTokenValidator _tokenValidator;

        [HttpGet("danger")]
        public async Task<IActionResult> Danger()
        {
            Console.WriteLine("Danger is being called ...");
            Process.Start("cat /etc/shadow");

            return Ok();
        }

        [HttpGet("danger2")]
        public async Task<IActionResult> Danger2()
        {
            Console.WriteLine("Danger2 is being called ...");
            Process.Start("cat /etc/shadow");

            return Ok();
        }

        [HttpPost("register")]
        [ProducesResponseType(typeof(RegisterRequest), 200)]
        [ProducesResponseType(typeof(ErrorResponse), 404)]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {

            //cod pentru failure sonarqube
            // int? input = null;
            // Console.WriteLine(input.Value);
            // int a = 10;
            // a = +5;
            // a = a;

            //

            Console.WriteLine("New register attempt v102: " + request.Email);


            if (!ModelState.IsValid)
            {
                return BadRequestModelState();
            }
            if (request.Password != request.ConfirmPassword)
            {
                return BadRequest(new ErrorResponse(ErrorResponse.Code.PASSWORDS_UNMATCH, "Passwords does not match !"));
            }

            if (await _userRepository.GetByEmail(request.Email) != null)
            {
                return Conflict(new ErrorResponse(ErrorResponse.Code.DUPLICATE_EMAIL, "Email already used !"));
            }

            if (await _userRepository.GetByUsername(request.Username) != null)
            {
                return Conflict(new ErrorResponse(ErrorResponse.Code.DUPLICATE_USERNAME, "Username already used !"));
            }


            await _userRepository.Create(new User { Email = request.Email, Username = request.Username, PasswordHash = _passwordHasher.HashPassword(request.Password) });


            return Ok();

        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            Console.WriteLine("New login attempt: " + request.Username);


            // if (!ModelState.IsValid)
            // {
            //     return BadRequestModelState();
            // }

            User user = await _userRepository.GetByUsername(request.Username);

            if (user == null)
            {
                return Unauthorized();
            }

            if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            {
                return Unauthorized();

            }



            return Ok(_authenticator.Authenticate(user));
        }




        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshTokenAction([FromBody] RefreshTokenRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequestModelState();
            }

            if (!_tokenValidator.Validate(request.RefreshToken))
            {
                return BadRequest(new ErrorResponse(ErrorResponse.Code.INVALID_REFRESH_TOKEN, "INVALID REFRESH TOKEN"));
            }

            RefreshToken refreshToken = await _refreshTokenRepository.GetByToken(request.RefreshToken);
            if (refreshToken == null)
            {
                return BadRequest(new ErrorResponse(ErrorResponse.Code.NOT_FOUND_REFRESH_TOKEN_DB, "INVALID REFRESH TOKEN"));
            }

            await _refreshTokenRepository.DeleteById(refreshToken.Id);

            User user = await _userRepository.GetById(refreshToken.IdUser);
            if (user == null)
            {
                return BadRequest(new ErrorResponse(ErrorResponse.Code.NOT_FOUND_USER_OF_REFRESH_TOKEN_DB, "INVALID REFRESH TOKEN"));
            }



            return Ok(_authenticator.Authenticate(user));
        }


        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            string id = HttpContext.User.FindFirstValue("id");
            if (!Guid.TryParse(id, out var userId))
            {
                return Unauthorized();
            }
            await _refreshTokenRepository.DeleteByIdUser(userId);


            return NoContent();
        }

        private IActionResult BadRequestModelState()
        {
            IEnumerable<string> Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage));
            return BadRequest(new ErrorResponse(ErrorResponse.Code.UNKNOWN, Errors));
        }
    }
}
