using MVC_WebApp.Data;
using MVC_WebApp.HelperService;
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

        public async Task<Appointment> newAppointment(Appointment appointment, CancellationToken cancellationToken)
        {
            await dbContext.Appointments.AddAsync(appointment, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
            return appointment;
        }
    }
}
