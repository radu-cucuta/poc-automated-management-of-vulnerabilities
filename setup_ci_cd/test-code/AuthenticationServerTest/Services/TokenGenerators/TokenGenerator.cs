

using AuthenticationServerTest.models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;

namespace AuthenticationServerTest.Services.TokenGenerators
{
    public class TokenGenerator
    {
        private readonly AuthenticationConfig _config;

        public TokenGenerator(IOptions<AuthenticationConfig> config)
        {
            _config = config.Value;
        }
        public string GenerateAccessToken(User user)
        {
            IEnumerable<Claim> claims = new List<Claim>() {
                new Claim("id",user.Id.ToString()),
                new Claim(ClaimTypes.Email,user.Email),
                new Claim(ClaimTypes.Name,user.Username),
            };

            return GenerateTokenTemplate(_config.Issuer, _config.Audience, _config.AccessTokenSecret, SecurityAlgorithms.HmacSha256, _config.AccessTokenExpirationMinutes, claims);
        }
        public string GenerateRefreshToken()
        {
            return GenerateTokenTemplate(_config.Issuer, _config.Audience, _config.RefreshTokenSecret, SecurityAlgorithms.HmacSha256, _config.RefreshTokenExpirationMinutes);
        }



        private string GenerateTokenTemplate(string issuer, string audience, string secretKey, string securityAlgortihms, string tokenExpiration, IEnumerable<Claim> claims = null)
        {
            SecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            SigningCredentials credentials = new SigningCredentials(key, securityAlgortihms);

            JwtSecurityToken token = new JwtSecurityToken(
                //issuer(emitent token)
                issuer,
                //audience (catre ce servere este destinat a fi folosit token-ul)
                audience,
                //claims (informatii despre user in format key=>value)
                claims,
                //valid incepand cu data de
                DateTime.UtcNow,
                //expira la data de
                DateTime.UtcNow.AddMinutes(double.Parse(tokenExpiration)),
            //credentialele de semnare
                credentials
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
