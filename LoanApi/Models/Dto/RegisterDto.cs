using System.ComponentModel.DataAnnotations;

namespace LoanApi.Models.Dto
{
    
        public class RegisterDto
        {
            [Required]
            [MaxLength(100)]
            public string FirstName { get; set; } = string.Empty;

            [Required]
            [MaxLength(100)]
            public string LastName { get; set; } = string.Empty;

            [Range(18, 120)]
            public int Age { get; set; }

            [Range(0, double.MaxValue)]
            public decimal Salary { get; set; }

            [Required]
            [MaxLength(100)]
            public string UserName { get; set; } = string.Empty;

            [Required]
            [MinLength(8)]
            [MaxLength(100)]
            public string Password { get; set; } = string.Empty;
        }
    
}
