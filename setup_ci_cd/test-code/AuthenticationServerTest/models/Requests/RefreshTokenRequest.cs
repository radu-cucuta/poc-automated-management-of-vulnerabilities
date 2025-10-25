using System.ComponentModel.DataAnnotations;

namespace AuthenticationServerTest.models.Requests
{
    public class RefreshTokenRequest
    {
        [Required]
        public string RefreshToken { get; set; }
    }
}
