using AuthenticationServerTest.models;
using AuthenticationServerTest.models.Responses;
using AuthenticationServerTest.Services.RefreshTokenRepository;
using AuthenticationServerTest.Services.TokenGenerators;

namespace AuthenticationServerTest.Services.Authenticator
{
    public class Authenticator
    {
        private readonly TokenGenerator _tokenGenerator;
        private readonly IRefreshTokenRepository _refreshTokenRepository;

        public Authenticator(TokenGenerator tokenGenerator, IRefreshTokenRepository refreshTokenRepository)
        {
            _refreshTokenRepository = refreshTokenRepository;
            _tokenGenerator = tokenGenerator;
        }

        public AuthenticatedLoginResponse Authenticate(User user)
        {
            string refreshToken = _tokenGenerator.GenerateRefreshToken();
            RefreshToken refreshTokenDTO = new RefreshToken()
            {
                IdUser = user.Id,
                Token = refreshToken
            };

            _refreshTokenRepository.DeleteByIdUser(user.Id);
            _refreshTokenRepository.Create(refreshTokenDTO);


            return new AuthenticatedLoginResponse() { AccessToken = _tokenGenerator.GenerateAccessToken(user), RefreshToken = refreshToken };
        }
    }
}
