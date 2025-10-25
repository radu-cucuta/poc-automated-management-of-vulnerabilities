namespace DataServerAPI.models
{
    public class AuthenticationConfig
    {
        public string AccessTokenSecret { get; set; }
        public string AccessTokenExpirationMinutes { get; set; }
        public string Audience { get; set; }
        public string Issuer { get; set; }
    }
}
