using System.ComponentModel.DataAnnotations;

namespace BankingSystem.Domain.Dtos
{
    public class MerchantCreateDto
    {

        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }


        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50, ErrorMessage = "Name must not exceed 100 characters.")]
        public string Name { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; }
    }
}