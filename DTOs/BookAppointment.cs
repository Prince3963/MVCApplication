using MVC_WebApp.Enum;

namespace MVC_WebApp.DTOs
{
    public class BookAppointment
    {
        public string PatientName { get; set; }
        public int DoctorId { get; set; }
        public string PateintPhone { get; set; }
        public DateTime AppointmentDate { get; set; }
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;
    }
}
