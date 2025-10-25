using AuthenticationServerTest.models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace AuthenticationServerTest.Services.TokenValidators
{
    public class RefreshTokenValidator
    {
        private readonly AuthenticationConfig _config;

        public RefreshTokenValidator(IOptions<AuthenticationConfig> config)
        {
            _config = config.Value;
        }

        public bool Validate(string refreshToken)
        {
            TokenValidationParameters tokenParams = new TokenValidationParameters()
            {
                ValidateIssuer = true,
                ValidIssuer = _config.Issuer,

                ValidateAudience = true,
                ValidAudience = _config.Audience,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config.RefreshTokenSecret)),

                //default un token este acceptat 5 minute chiar daca e expirat asa ca punem pe zero
                ClockSkew = TimeSpan.Zero
            };

            JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();

            try
            {
                tokenHandler.ValidateToken(refreshToken, tokenParams,out SecurityToken validatedToken);
                return true;

            }catch(Exception e)
            {
                return false;
            }
        }
    }
}
