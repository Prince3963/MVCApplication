using MVC_WebApp.DTOs;
using MVC_WebApp.Enum;
using MVC_WebApp.HelperService;
using MVC_WebApp.Models;

namespace MVC_WebApp.Service.Interface
{
    public interface IAppoinmentService
    {
        Task<HttpResponse<BookAppointment>> NewAppointment(BookAppointment appointment, CancellationToken cancellationToken);
        Task<HttpResponse<List<Appointment>>> GetAppointments(int? doctorId, AppointmentStatus status, CancellationToken cancellationToken);
        Task<HttpResponse<Appointment>> GetAppointmentById(int appointmentId, CancellationToken cancellationToken);
        Task<HttpResponse<UpdateAppointment>> UpdateAppointment(int id, UpdateAppointment appointment, CancellationToken cancellationToken);
        Task<HttpResponse<bool>> DeleteAppointment(int id, CancellationToken cancellationToken);
    }
}
