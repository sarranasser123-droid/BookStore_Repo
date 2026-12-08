using System.ComponentModel.DataAnnotations;

namespace Book_Store.DTOs
{
    public class AuthResponseDto
    {
        public string Token { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
    }
}
