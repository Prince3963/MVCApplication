using Microsoft.EntityFrameworkCore;
using MVC_WebApp.Data;
using MVC_WebApp.Enum;
using MVC_WebApp.Models;
using MVC_WebApp.Repository.Interfaces;

namespace MVC_WebApp.Repository
{
    public class AppointmentRepo : IAppoinment
    {
        private readonly ClinicDbContext dbContext;
        public AppointmentRepo(ClinicDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<List<Appointment>> GetAppointments(int? doctorId, AppointmentStatus status, CancellationToken cancellationToken)
        {
            var result = await dbContext.Appointments.Include(a => a.Doctors).ToListAsync(cancellationToken);

            if (doctorId.HasValue)
            {
                result = result.Where(a => a.DoctorId == doctorId.Value).ToList();
            }

            if (status != null)
            {
                result = result.Where(a => a.Status == status).ToList();
            }
            return result;
        }

        public async Task<Appointment> newAppointment(Appointment appointment, CancellationToken cancellationToken)
        {
            await dbContext.Appointments.AddAsync(appointment, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
            return appointment;
        }
    }
}
