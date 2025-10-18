using System.ComponentModel.DataAnnotations;

namespace TaskHub.DTOs
{
    public class UpdateUserDto
    {
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; }

        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }
    }
}