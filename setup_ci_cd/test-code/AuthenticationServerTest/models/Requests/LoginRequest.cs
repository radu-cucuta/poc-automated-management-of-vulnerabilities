using System.ComponentModel.DataAnnotations;

namespace AuthenticationServerTest.models.Requests
{
    /// <summary>
    /// login request
    /// </summary>
    public class LoginRequest
    {
        /// <summary>
        /// usernames
        /// </summary>
        [Required]
        public required string Username {  get; set; }

        [Required]
        public required string Password { get; set; }
    }
}
