namespace ClinicManagementSystem.Models
{
    public class Appointment
    {
        public int AppointmentID { get; set; }
        public int PatientID { get; set; }
        public string PatientName { get; set; } = "";
        public int DoctorID { get; set; }
        public string DoctorName { get; set; } = "";
        public DateTime AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }
        public string Status { get; set; } = "Scheduled";
        public string Notes { get; set; } = "";
        public DateTime CreatedAt { get; set; }

        public string DateTimeDisplay =>
            $"{AppointmentDate:dd/MM/yyyy} {AppointmentTime:hh\\:mm}";
    }
}
