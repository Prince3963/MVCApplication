using Microsoft.EntityFrameworkCore;
using MVC_WebApp.Data;
using MVC_WebApp.Models;
using MVC_WebApp.Repository.Interfaces;

namespace MVC_WebApp.Repository
{
    public class DoctorRepo : IDoctor
    {
        private readonly ClinicDbContext dbContext;
        public DoctorRepo(ClinicDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<Doctor> AddDoctor(Doctor doctor, CancellationToken cancellationToken)
        {
            await dbContext.Doctors.AddAsync(doctor, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
            return doctor;
        }

        public async Task<Doctor> DoctorByEmail(string email, CancellationToken cancellationToken)
        {
            var result = await dbContext.Doctors.FirstOrDefaultAsync(e => e.Email == email);
            return result;
        }

        public async Task<Doctor> DoctorById(int id, CancellationToken cancellationToken)
        {
            var result = await dbContext.Doctors.FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
            if (result == null)
            {
                return null;
            }

            return result;
        }

        public async Task<List<Doctor>> GetDoctor(CancellationToken cancellationToken)
        {
            var result = await dbContext.Doctors.Where(d => d.IsAvailable == true)
                .ToListAsync(cancellationToken);
            return result;
        }
    }
}
