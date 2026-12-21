using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MVC_WebApp.DTOs;
using MVC_WebApp.Enum;
using MVC_WebApp.Models;
using MVC_WebApp.Service.Interface;

namespace MVC_WebApp.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly IAppoinmentService appoinmentService;
        private readonly IDoctorService doctorService;
        public AppointmentController(IAppoinmentService appoinmentService, IDoctorService doctorService)
        {
            this.appoinmentService = appoinmentService;
            this.doctorService = doctorService;
        }

        [HttpPost]
        public async Task<IActionResult> BookAppointment(BookAppointment appointmenr, CancellationToken cancellationToken)
        {
            var response = await appoinmentService.NewAppointment(appointmenr, cancellationToken);
            if (response.Success)
            {
                return RedirectToAction("Index");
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

        [HttpGet("GetAppointmentById")]
        public async Task<IActionResult> GetAppointmentById(int appointmentId, CancellationToken cancellationToken)
        {
            var result = await appoinmentService.GetAppointmentById(appointmentId, cancellationToken);
            if (!result.Success)
            {
                return NotFound();
            }
            return View(result);
        }

        [HttpPut("UpdateAppointment")]
        public async Task<IActionResult> UpdateAppointment(int id, UpdateAppointment appointment, CancellationToken cancellationToken)
        {
            var result = await appoinmentService.UpdateAppointment(id, appointment, cancellationToken);
            if (!result.Success)
            {
                return StatusCode(result.StatusCode, result.Message);
            }

            return View(result);
        }

        [HttpDelete("DeleteAppointment/{id}")]
        public async Task<IActionResult> DeleteAppointment(int id, CancellationToken cancellationToken)
        {
            var result = await appoinmentService.DeleteAppointment(id, cancellationToken);
            if (!result.Success)
            {
                return StatusCode(result.StatusCode, result.Message);
            }

            return Ok(result);
        }
    }
}
