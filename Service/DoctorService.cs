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
                    IsAvailable = doctor.IsAvailable,
                    Email = doctor.Email,
                    Password = doctor.Password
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

        public async Task<HttpResponse<Login>> LoginDoctor(Login login, CancellationToken cancellationToken)
        {
            var response = new HttpResponse<Login>();
            try
            {
                var existDoctor = await doctorRepo.DoctorByEmail(login.Email, cancellationToken);
                if (existDoctor == null)
                {
                    response.Success = false;
                    response.Message = "Doctor not found";
                    response.StatusCode = 404;

                    return response;
                }

                existDoctor.Email = login.Email;
                existDoctor.Password =  login.Password;

                response.Success = true;
                response.Message = "Login Successfull";
                response.StatusCode = 200;

            }
            catch(Exception ex)
            {
                Console.WriteLine($"An error occured : {ex.Message}");
                response.Message = "Something went wrong";
                response.StatusCode = 500;
                response.Success = false;
            }
            return response;
        }
    }
}
