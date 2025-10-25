using System.ComponentModel.DataAnnotations;

namespace AuthenticationServerTest.models
{
    public class RefreshToken
    {
        [Required]
        public Guid Id{ get; set; }
        [Required]
        public Guid IdUser { get; set; }
        [Required]
        public string Token { get; set; }
    }
}
