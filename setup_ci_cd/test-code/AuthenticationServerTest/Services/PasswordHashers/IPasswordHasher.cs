namespace AuthenticationServerTest.Services.PasswordHashers
{
    public interface IPasswordHasher
    {
        string HashPassword(string Password);
        bool VerifyPassword(string Password, string Hash);
    }
}
