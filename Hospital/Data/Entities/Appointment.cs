namespace Hospital.Data.Entities
{
    public class Appointment
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public Patient patient { get; set;}
        public int DoctorId { get; set; }
        public Doctor doctor { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Status { get; set; }
        public ICollection<AppointmentLog> AppointmentLogs { get; set; }

    }
}
