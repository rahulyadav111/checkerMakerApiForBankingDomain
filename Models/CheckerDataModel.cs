using System.ComponentModel.DataAnnotations;

namespace CheckerAndMakerApp_23_12_2025.Models
{
    public class CheckerDataModel
    {
        public int id { get; set; }
        public int paymentId { get; set; }
        public int PayAmount { get; set; }
        public string PayType { get; set; }
        public DateTime PayDate { get; set; }
        public string PayName { get; set; }
        [RegularExpression(@"^\D{16}$")]
        public string AccountNumber { get; set; }
        public string AccountType { get; set; }
        public string PaymentBy { get; set; }
        public string PaymentStatus { get; set; }
        public string ApproverBy { get; set; }
        public string ApproverStatus { get; set; }
        public DateTime ApproverDate { get; set; }
    }
}
