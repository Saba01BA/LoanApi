using System.ComponentModel.DataAnnotations;

namespace LoanApi.Models
{
    public class User
    {
        public int Id { get; set; }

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

        public bool IsBlocked { get; set; } = false;

        [Required]
        [MaxLength(100)]
        public string UserName { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public string Role { get; set; } = "User";
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();

    }
}
