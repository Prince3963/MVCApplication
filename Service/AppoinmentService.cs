using System.Runtime.Intrinsics.Arm;
using MVC_WebApp.DTOs;
using MVC_WebApp.Enum;
using MVC_WebApp.HelperService;
using MVC_WebApp.Models;
using MVC_WebApp.Repository.Interfaces;
using MVC_WebApp.Service.Interface;

namespace MVC_WebApp.Service
{
    public class AppoinmentService : IAppoinmentService
    {
        private readonly IAppoinment appoinmentRepo;
        private readonly IDoctor doctorRepo;
        public AppoinmentService(IAppoinment appoinmentRepo, IDoctor doctorRepo)
        {
            this.appoinmentRepo = appoinmentRepo;
            this.doctorRepo = doctorRepo;
        }

        public async Task<HttpResponse<BookAppointment>> NewAppointment(BookAppointment appointment, CancellationToken cancellationToken)
        {
            var response = new HttpResponse<BookAppointment>();
            try
            {
                //Check the appointment date
                if (appointment.AppointmentDate <= DateTime.Now)
                {
                    response.StatusCode = 400;
                    response.Message = "Appointment date is not valid";
                    response.Success = false;

                    return response;
                }

                var doctor = await doctorRepo.DoctorById(appointment.DoctorId, cancellationToken);

                var newAppointment = new Appointment
                {
                    PatientName = appointment.PatientName,
                    PatientPhone = appointment.PateintPhone,
                    AppointmentDate = appointment.AppointmentDate,
                    Status = appointment.Status,
                    DoctorId = doctor.Id
                };

                await appoinmentRepo.newAppointment(newAppointment, cancellationToken);

                response.StatusCode = 201;
                response.Message = "Appointment booked successfully.";
                response.Success = true;
                response.Data = appointment;
            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.Message = $"An error occurred while booking the appointment: {ex.Message}";
                response.Success = false;
                response.Data = null;
            }
            return response;
        }

        public async Task<HttpResponse<List<Appointment>>> GetAppointments(int? doctorId, AppointmentStatus status, CancellationToken cancellationToken)
        {
            var response = new HttpResponse<List<Appointment>>();
            try
            {
                var result = await appoinmentRepo.GetAppointments(doctorId, status, cancellationToken);

                response.StatusCode = 200;
                response.Message = "Appointments retrieved successfully.";
                response.Success = true;
                response.Data = result;
            }
            catch(Exception ex)
            {
                response.StatusCode = 500;
                response.Message = $"An error occurred while retrieving appointments: {ex.Message}";
                response.Success = false;
                response.Data = null;
            }
            return response;
        }

        public async Task<HttpResponse<Appointment>> GetAppointmentById(int appointmentId, CancellationToken cancellationToken)
        {
            var response = new HttpResponse<Appointment>();
            try
            {
                var result = await appoinmentRepo.GetAppointmentById(appointmentId, cancellationToken);

                if (result == null)
                {
                    response.StatusCode = 404;
                    response.Message = "Appointment not found.";
                    response.Success = false;

                    return response;
                }

                response.StatusCode = 200;
                response.Message = "Appointment retrieved successfully.";
                response.Success = true;
                response.Data = result;
            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.Message = $"An error occurred while retrieving the appointment: {ex.Message}";
                response.Success = false;
            }
            return response;
        }

        public async Task<HttpResponse<UpdateAppointment>> UpdateAppointment(int id, UpdateAppointment appointment, CancellationToken cancellationToken)
        {
            var response = new HttpResponse<UpdateAppointment>();

            try
            {
                // 1. Get existing appointment
                var existingAppointment =
                    await appoinmentRepo.GetAppointmentById(id, cancellationToken);

                if (existingAppointment == null)
                {
                    response.StatusCode = 404;
                    response.Message = "Appointment not found.";
                    response.Success = false;
                    return response;
                }

                // 2. Validate appointment date
                if (appointment.AppointmentDate <= DateTime.Now)
                {
                    response.StatusCode = 400;
                    response.Message = "Appointment date must be in the future.";
                    response.Success = false;
                    return response;
                }

                // 3. Check doctor
                var existingDoctor =
                    await doctorRepo.DoctorById(appointment.DoctorId, cancellationToken);

                if (existingDoctor == null)
                {
                    response.StatusCode = 404;
                    response.Message = "Doctor not found.";
                    response.Success = false;
                    return response;
                }

                // 4. Check doctor availability
                if (!existingDoctor.IsAvailable)
                {
                    response.StatusCode = 400;
                    response.Message = "Selected doctor is not available.";
                    response.Success = false;
                    return response;
                }

                // 5. Update appointment fields
                existingAppointment.AppointmentDate = appointment.AppointmentDate;
                existingAppointment.Status = appointment.Status;
                existingAppointment.DoctorId = existingDoctor.Id;

                // 6. Save changes
                await appoinmentRepo.UpdateAppointment(
                    existingAppointment, cancellationToken);

                response.StatusCode = 200;
                response.Message = "Appointment updated successfully.";
                response.Success = true;
                response.Data = appointment;
            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.Message = $"An error occurred while updating the appointment: {ex.Message}";
                response.Success = false;
            }

            return response;
        }

        public async Task<HttpResponse<bool>> DeleteAppointment(int id, CancellationToken cancellationToken)
        {
            var response = new HttpResponse<bool>();

            try
            {
                var appointmentExist =
                    await appoinmentRepo.GetAppointmentById(id, cancellationToken);

                if (appointmentExist == null)
                {
                    response.StatusCode = 404;
                    response.Message = "Appointment does not exist.";
                    response.Success = false;
                    return response;
                }

                var result = await appoinmentRepo.DeleteAppointment(
                    appointmentExist.AppointmentId,
                    cancellationToken);

                if (!result)
                {
                    response.StatusCode = 404;
                    response.Message = "Appointment could not be deleted.";
                    response.Success = false;
                    return response;
                }

                response.StatusCode = 200;
                response.Message = "Appointment successfully deleted.";
                response.Success = true;
                response.Data = true;
            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.Message = $"An error occurred while deleting the appointment: {ex.Message}";
                response.Success = false;
            }

            return response;
        }
    }
}
