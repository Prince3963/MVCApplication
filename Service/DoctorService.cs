using MVC_WebApp.DTOs;
using MVC_WebApp.HelperService;
using MVC_WebApp.Models;
using MVC_WebApp.Repository.Interfaces;
using MVC_WebApp.Service.Interface;

namespace MVC_WebApp.Service
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctor doctorRepo;
        public DoctorService(IDoctor doctorRepo)
        {
            this.doctorRepo = doctorRepo;
        }
        public async Task<HttpResponse<AddDoctor>> AddDoctor(AddDoctor doctor, CancellationToken cancellationToken)
        {
            var response = new HttpResponse<AddDoctor>();
            try
            {
                var newDoctor = new Doctor
                {
                    FullName = doctor.FullName,
                    Specialization = doctor.Specialization,
                    ConsultationFee = doctor.ConsultationFee,
                    IsAvailable = doctor.IsAvailable
                };

                await doctorRepo.AddDoctor(newDoctor, cancellationToken);

                response.StatusCode = 201;
                response.Message = "Doctor added successfully.";    
                response.Data = doctor;
                response.Success = true;
            }
            catch(Exception ex)
            {
                response.StatusCode = 500;
                response.Message = $"An error occurred while adding the doctor: {ex.Message}";
                response.Success = false;
            }
            return response;
        }

        public async Task<HttpResponse<List<Doctor>>> GetDoctor(CancellationToken cancellationToken)
        {
            var response = new HttpResponse<List<Doctor>>();
            try
            {
                var result = await doctorRepo.GetDoctor(cancellationToken);

                response.Data = result;
                response.Message = "Data retrived successfully";
                response.StatusCode = 200;
                response.Success = true;
            }
            catch(Exception ex)
            {
                response.StatusCode = 500;
                response.Message = $"An error occurred while getting the doctor: {ex.Message}";
                response.Success = false;
            }

            return response;
        }
    }
}
