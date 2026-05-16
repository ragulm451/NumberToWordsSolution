using System.ComponentModel.DataAnnotations;

namespace NumberToWordsSolution.Models
{
    public class ConversionViewModel
    {
        [Required]
        [Range(0, 999999999.99)]
        public decimal Amount { get; set; }

        public string Result { get; set; }
    }
}