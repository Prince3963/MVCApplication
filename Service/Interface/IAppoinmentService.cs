using MVC_WebApp.DTOs;
using MVC_WebApp.HelperService;

namespace MVC_WebApp.Service.Interface
{
    public interface IAppoinmentService
    {
        Task<HttpResponse<BookAppointment>> NewAppointment(BookAppointment appointment, CancellationToken cancellationToken);
    }
}
