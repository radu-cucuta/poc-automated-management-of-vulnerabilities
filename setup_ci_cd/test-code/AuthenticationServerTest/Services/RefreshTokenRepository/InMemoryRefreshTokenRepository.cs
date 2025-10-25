
using AuthenticationServerTest.models;

namespace AuthenticationServerTest.Services.RefreshTokenRepository
{
    public class InMemoryRefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly List<RefreshToken> _refreshTokens = new List<RefreshToken>();
        public Task Create(RefreshToken refreshToken)
        {
            refreshToken.Id = Guid.NewGuid();
            _refreshTokens.Add(refreshToken);
            return  Task.CompletedTask;
        }

        public Task DeleteById(Guid id)
        {
            _refreshTokens.RemoveAll(x => x.Id == id);
            return Task.CompletedTask;
        }

        public Task DeleteByIdUser(Guid idUser)
        {
            _refreshTokens.RemoveAll(x => x.IdUser == idUser);
            return Task.CompletedTask;
        }

        public async Task<RefreshToken> GetByToken(string token)
        {
            return await Task.FromResult(_refreshTokens.FirstOrDefault(item => item.Token == token));
        }

    }
}
