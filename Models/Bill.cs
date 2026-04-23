namespace ClinicManagementSystem.Models
{
    public class Bill
    {
        public int BillID { get; set; }
        public int PatientID { get; set; }
        public string PatientName { get; set; } = "";
        public int? AppointmentID { get; set; }
        public decimal Amount { get; set; }
        public string PaymentStatus { get; set; } = "Pending";
        public DateTime? PaymentDate { get; set; }
        public DateTime BillDate { get; set; }
        public string Description { get; set; } = "";
    }
}
