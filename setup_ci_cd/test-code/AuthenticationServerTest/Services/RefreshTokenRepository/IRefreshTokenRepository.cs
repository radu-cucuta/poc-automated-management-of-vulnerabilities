using AuthenticationServerTest.models;

namespace AuthenticationServerTest.Services.RefreshTokenRepository
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshToken> GetByToken(string token);
        Task DeleteById(Guid id);
        Task DeleteByIdUser(Guid idUser);
        Task Create(RefreshToken refreshToken);
    }
}
