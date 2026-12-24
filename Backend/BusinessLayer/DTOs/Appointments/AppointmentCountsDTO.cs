namespace BusinessLayer.DTOs.Appointments;

public class AppointmentCountsDTO
{
    public int Total { get; set; }
    public int Confirmed { get; set; }
    public int Cancelled { get; set; }
    public int Completed { get; set; }
}
