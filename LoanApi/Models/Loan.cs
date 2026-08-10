using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LoanApi.Models
{
    public class Loan
    {
        [Required]
        public LoanType? LoanType { get; set; }
        [Required]
        public decimal Amount { get; set; }
        [Required]
        public string Status { get; set; } = string.Empty;
        
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum LoanType
    {
        CarLoan,
        FastLoan,
        InstallmentPayment
    }
}
