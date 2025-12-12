using System.ComponentModel.DataAnnotations;

namespace VueTestApp.Server.Models
{
    public class Loan
    {
        public LoanStatus Status { get; set; }

        [Key]
        public string Number { get; set; }

        public decimal Amount { get; set; }

        public int TermValue { get; set; }

        public decimal InterestValue { get; set; }

        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset ModifiedAt { get; set; }
    }
}
