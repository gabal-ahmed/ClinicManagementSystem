namespace ClinicManagementSystem.Models
{
    public class Doctor
    {
        public int DoctorID { get; set; }
        public string FullName { get; set; } = "";
        public string Specialty { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public bool IsAvailable { get; set; } = true;

        public override string ToString() => FullName;
    }
}
