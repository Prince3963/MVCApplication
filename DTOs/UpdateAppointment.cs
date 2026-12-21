using MVC_WebApp.Enum;

namespace MVC_WebApp.DTOs
{
    public class UpdateAppointment
    {
        public string PatientName { get; set; }
        public string PatientPhone { get; set; }
        public DateTime AppointmentDate { get; set; }
        public AppointmentStatus Status { get; set; }
        public int DoctorId { get; set; }
        public string DoctorName { get; set; }
    }
}
