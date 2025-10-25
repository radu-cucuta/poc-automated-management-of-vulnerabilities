using AuthenticationServerTest.models;

namespace AuthenticationServerTest.Services.UserRepositories
{
    public class InMemoryUserRepository : IUserRepository
    {
        private readonly List<User> _users = new List<User>();
        public async Task<User> Create(User user)
        {
            user.Id =  Guid.NewGuid();
            _users.Add(user);
            return await Task.FromResult(user);
        }

        public async Task<User?> GetByEmail(string email)
        {
            return await Task.FromResult(_users.FirstOrDefault(x => x.Email == email));
        }

        public async Task<User?> GetById(Guid id)
        {
            return await Task.FromResult(_users.FirstOrDefault(x => x.Id == id));
        }

        public async Task<User?> GetByUsername(string Username)
        {
            return await Task.FromResult(_users.FirstOrDefault(x => x.Username == Username));
        }
    }
}
