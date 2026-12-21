using Microsoft.AspNetCore.Http.HttpResults;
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

        public async Task<bool> DeleteAppointment(int appointmentId, CancellationToken cancellationToken)
        {
            var appointment = await dbContext.Appointments.FirstOrDefaultAsync(a => a.AppointmentId == appointmentId, cancellationToken);

            if (appointment == null)
            {
                return false;
            }

            dbContext.Appointments.Remove(appointment);
            await dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<Appointment> GetAppointmentById(int appointmentId, CancellationToken cancellationToken)
        {
            var appointmentExist = await dbContext.Appointments
                .Include(d => d.Doctors)
                .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId, cancellationToken);

            if (appointmentExist == null)
            {
                return null;
            }

            return appointmentExist;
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

        public async Task<Appointment> UpdateAppointment(Appointment appointment, CancellationToken cancellationToken)
        {
            dbContext.Appointments.Update(appointment);
            await dbContext.SaveChangesAsync(cancellationToken);
            return appointment;
        }
    }
}
