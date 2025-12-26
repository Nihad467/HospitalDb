namespace Hospital.Data.Entities;

    public class Doctor
    {
     public int ID { get; set; }
     public string FullName { get; set; }
    public ICollection<Appointment> Appointments { get; set; }

}

