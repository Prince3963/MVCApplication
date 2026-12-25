using MVC_WebApp.DTOs;
using MVC_WebApp.HelperService;
using MVC_WebApp.Models;

namespace MVC_WebApp.Service.Interface
{
    public interface IDoctorService
    {
        Task<HttpResponse<AddDoctor>> AddDoctor(AddDoctor doctor, CancellationToken cancellationToken);
        Task<HttpResponse<List<Doctor>>> GetDoctor(CancellationToken cancellationToken);
        Task<HttpResponse<Login>> LoginDoctor(Login login, CancellationToken cancellationToken);
    }
}
