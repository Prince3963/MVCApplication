using MVC_WebApp.Enum;

namespace MVC_WebApp.DTOs
{
    public class UpdateAppointment
    {
        public int AppointmentId { get; set; }

        public int DoctorId { get; set; }

        public DateTime AppointmentDate { get; set; }

        public AppointmentStatus Status { get; set; }
    }
}
