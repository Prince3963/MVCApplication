using MVC_WebApp.Models;

namespace MVC_WebApp.Repository.Interfaces
{
    public interface IDoctor
    {
        Task<Doctor> AddDoctor(Doctor doctor, CancellationToken cancellationToken);
        Task<Doctor> DoctorById(int id, CancellationToken cancellationToken);
        Task<Doctor> DoctorByEmail(string email, CancellationToken cancellationToken);
        Task<List<Doctor>> GetDoctor(CancellationToken cancellationToken);
    }
}
