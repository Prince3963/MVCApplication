using MVC_WebApp.Models;

namespace MVC_WebApp.Repository.Interfaces
{
    public interface IAppoinment
    {
        Task<Appointment> newAppointment(Appointment appointment, CancellationToken cancellationToken);
    }
}
