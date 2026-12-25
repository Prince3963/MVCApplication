using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MVC_WebApp.DTOs;
using MVC_WebApp.Enum;
using MVC_WebApp.Models;
using MVC_WebApp.Repository;
using MVC_WebApp.Repository.Interfaces;
using MVC_WebApp.Service.Interface;

namespace MVC_WebApp.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly IAppoinmentService appoinmentService;
        private readonly IDoctorService doctorService;
        private readonly IAppoinment appoinmentRepo;

        public AppointmentController(IAppoinmentService appoinmentService, IDoctorService doctorService, IAppoinment appoinmentRepo)
        {
            this.appoinmentService = appoinmentService;
            this.doctorService = doctorService;
            this.appoinmentRepo = appoinmentRepo;
        }

        private async Task LoadEditDropdowns(CancellationToken cancellationToken)
        {
            var doctors = await doctorService.GetDoctor(cancellationToken);

            ViewBag.Doctors = doctors.Data ?? new List<Doctor>();
            ViewBag.Statuses = System.Enum.GetValues<AppointmentStatus>();
        }

        [HttpPost]
        public async Task<IActionResult> BookAppointment(BookAppointment appointmenr, CancellationToken cancellationToken)
        {
            var response = await appoinmentService.NewAppointment(appointmenr, cancellationToken);
            if (response.Success)
            {
                return RedirectToAction("GetAppointment");
            }

            // Reload doctors if booking fails
            var doctors = await doctorService.GetDoctor(cancellationToken);
            ViewBag.Doctors = doctors.Data;

            return View(appointmenr);
        }

        [HttpGet]
        public async Task<IActionResult> BookAppointment(CancellationToken cancellationToken)
        {

            var doctors = await doctorService.GetDoctor(cancellationToken);
            ViewBag.doctors = doctors.Data;
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> GetAppointment(int? doctorId, AppointmentStatus status, CancellationToken cancellationToken)
        {
            var result = await appoinmentService.GetAppointments(
                doctorId, status, cancellationToken);

            // Load doctors for the filter dropdown
            var doctors = await doctorService.GetDoctor(cancellationToken);

            ViewBag.Doctors = doctors.Data;
            ViewBag.Statuses = System.Enum.GetValues(typeof(AppointmentStatus));

            if (!result.Success)
            {
                return View(new List<Appointment>());
            }

            return View(result.Data);
        }

        //Edit Appointment
        [HttpGet]
        public async Task<IActionResult> EditAppointment(int id, CancellationToken cancellationToken)
        {
            var appointment = await appoinmentRepo.GetAppointmentById(id, cancellationToken);

            if (appointment == null)
            {
                return NotFound();
            }

            var model = new UpdateAppointment
            {
                AppointmentId = appointment.AppointmentId,
                DoctorId = appointment.DoctorId,
                AppointmentDate = appointment.AppointmentDate,
                Status = appointment.Status
            };

            var doctors = await doctorService.GetDoctor(cancellationToken);

            ViewBag.Doctors = doctors.Data;
            ViewBag.Statuses = System.Enum.GetValues<AppointmentStatus>();

            return View(model);
        }

        //Edit Appointment
        [HttpPost]
        public async Task<IActionResult> EditAppointment(int id, UpdateAppointment appointment, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                await LoadEditDropdowns(cancellationToken);
                return View(appointment);
            }

            var result = await appoinmentService.UpdateAppointment(
                id, appointment, cancellationToken);

            if (result.Success)
            {
                return RedirectToAction("GetAppointment");
            }

            ViewBag.ErrorMessage = result.Message;

            await LoadEditDropdowns(cancellationToken);

            return View(appointment);
        }

        //[HttpDelete("DeleteAppointment/{id}")]
        //public async Task<IActionResult> DeleteAppointment(int id, CancellationToken cancellationToken)
        //{
        //    var result = await appoinmentService.DeleteAppointment(id, cancellationToken);
        //    if (!result.Success)
        //    {
        //        return StatusCode(result.StatusCode, result.Message);
        //    }

        //    return Ok(result);
        //}

        [HttpGet]
        public async Task<IActionResult> DeleteAppointment(int id, CancellationToken cancellationToken)
        {
            var result = await appoinmentService.GetAppointmentById(
                id, cancellationToken);

            if (result == null || !result.Success || result.Data == null)
            {
                return NotFound();
            }

            return View(result.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmDeleteAppointment(int id, CancellationToken cancellationToken)
        {
            var result = await appoinmentService.DeleteAppointment(id, cancellationToken);

            if (!result.Success)
            {
                return NotFound(result.Message);
            }

            TempData["SuccessMessage"] = result.Message;

            return RedirectToAction("GetAppointment");
        }
    }
}
