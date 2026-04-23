namespace ClinicManagementSystem.Models
{
    public class Patient
    {
        public int PatientID { get; set; }
        public string FullName { get; set; } = "";
        public DateTime? DateOfBirth { get; set; }
        public string Gender { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public string Address { get; set; } = "";
        public string BloodType { get; set; } = "";
        public DateTime CreatedAt { get; set; }

        public int? Age => DateOfBirth.HasValue
            ? (int)((DateTime.Now - DateOfBirth.Value).TotalDays / 365.25)
            : null;

        public override string ToString() => FullName;
    }
}
