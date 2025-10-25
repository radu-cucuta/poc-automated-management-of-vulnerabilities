namespace AuthenticationServerTest.models
{
    public class AuthenticationConfig
    {
        public string AccessTokenSecret { get; set; }
        public string AccessTokenExpirationMinutes { get; set; }
        public string Audience { get; set; }
        public string Issuer { get; set; }

        public string RefreshTokenSecret { get; set; }
        public string RefreshTokenExpirationMinutes { get; set; }
    }
}
