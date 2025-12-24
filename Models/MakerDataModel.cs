using System.ComponentModel.DataAnnotations;

namespace CheckerAndMakerApp_23_12_2025.Models
{
    public class MakerDataModel
    {
        public int id { get; set; }
        public int paymentId { get; set; }
        public int PayAmount { get; set; }
        public string PayType { get; set; }
       public DateTime PayDate { get; set; }
        public string PayName { get; set; }
        [Required]
        [StringLength(16, MinimumLength = 16, ErrorMessage = "Account number must be 16 digits.")]
        //[RegularExpression(@"^\d{15}$", ErrorMessage = "Account number must contain only digits.")]
        [RegularExpression(@"^\D{16}$")]
        public string AccountNumber { get; set; }
        public string AccountType { get; set; }
        public string PaymentBy { get; set; }
        public string PaymentStatus { get; set; }


    }
}
