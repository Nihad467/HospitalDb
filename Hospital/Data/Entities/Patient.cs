namespace Hospital.Data.Entities
{
    public class Patient
    {
        public int ID { get; set; }
        public string FullName { get; set; }
        public DateTime  Date { get; set; }
        public ICollection<Appointment> Appointments { get; set; }

    }
}
