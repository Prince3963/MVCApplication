using MVC_WebApp.Enum;
using MVC_WebApp.Models;

namespace MVC_WebApp.Repository.Interfaces
{
    public interface IAppoinment
    {
        Task<Appointment> newAppointment(Appointment appointment, CancellationToken cancellationToken);
        Task<List<Appointment>> GetAppointments(int? doctorId, AppointmentStatus status, CancellationToken cancellationToken);
        Task<Appointment> GetAppointmentById(int appointmentId, CancellationToken cancellationToken);
        Task<Appointment> UpdateAppointment(Appointment appointment, CancellationToken cancellationToken);
        Task<bool> DeleteAppointment(int appointmentId, CancellationToken cancellationToken);
    }
}
