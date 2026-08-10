using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LoanApi.Models
{
    public class Loan
    {
        public int Id { get; set; }
        [Required]
        public LoanType? LoanType { get; set; }
        [Required]
        public decimal Amount { get; set; }
        [Required]
        public string Status { get; set; } = string.Empty;

        public int UserId { get; set; }
        public User User { get; set; } = null!;
        
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum LoanType
    {
        CarLoan,
        FastLoan,
        InstallmentPayment
    }
}
