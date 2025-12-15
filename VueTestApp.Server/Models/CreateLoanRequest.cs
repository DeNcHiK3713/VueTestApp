using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace VueTestApp.Server.Models
{
    public class CreateLoanRequest
    {
        [Required]
        [MinLength(1)]
        public string Number { get; set; }

        [Required]
        [Range(0d, double.PositiveInfinity, MinimumIsExclusive = true)]
        public decimal Amount { get; set; }

        [Required]
        [Range(0, int.MaxValue, MinimumIsExclusive = true)]
        public int TermValue { get; set; }

        [Required]
        [Range(0d, double.PositiveInfinity, MinimumIsExclusive = true)]
        public decimal InterestValue { get; set; }
    }
}
