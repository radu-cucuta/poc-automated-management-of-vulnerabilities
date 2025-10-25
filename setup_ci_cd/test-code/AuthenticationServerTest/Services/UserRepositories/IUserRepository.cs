using AuthenticationServerTest.models;

namespace AuthenticationServerTest.Services.UserRepositories
{
    public interface IUserRepository
    {
        Task<User?> GetById(Guid id);
        Task<User?> GetByEmail(string email);
        Task<User?> GetByUsername(string Username);
        Task<User> Create(User user);
    }
}
