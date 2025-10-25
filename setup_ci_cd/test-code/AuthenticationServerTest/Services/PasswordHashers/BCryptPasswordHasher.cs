namespace AuthenticationServerTest.Services.PasswordHashers
{
    public class BCryptPasswordHasher : IPasswordHasher
    {
        public string HashPassword(string Password)
        {
            return BCrypt.Net.BCrypt.HashPassword(Password);
        }

        public bool VerifyPassword(string Password, string Hash)
        {
            return BCrypt.Net.BCrypt.Verify(Password,Hash);
        }
    }
}
