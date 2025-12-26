namespace Hospital.Data.Entities
{
    public class AppointmentLog
    {
        public  int  ID { get; set; }
        public int AppointmentId { get; set; }
        public Appointment appointment { get; set; }
        public string ActionType { get; set; }
        public DateTime ActionDate { get; set; }
    }
}
