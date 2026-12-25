using Microsoft.AspNetCore.Mvc;
using MVC_WebApp.DTOs;
using MVC_WebApp.Models;
using MVC_WebApp.Service.Interface;

namespace MVC_WebApp.Controllers
{
    public class DoctorController : Controller
    {
        private readonly IDoctorService doctorService;
        public DoctorController(IDoctorService doctorService)
        {
            this.doctorService = doctorService;
        }

        [HttpGet]
        public IActionResult AddDoctor()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddDoctor(AddDoctor doctor, CancellationToken cancellationToken)
        {
            var response = await doctorService.AddDoctor(doctor, cancellationToken);
            if (response.Success)
            {
                return RedirectToAction("Index");
            }
            return View(Ok(response));
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var response = await doctorService.GetDoctor(cancellationToken);

            if (response.Success)
            {
                return View(response.Data);
            }

            return View(new List<Doctor>());
        }

        [HttpPost]
        public async Task<IActionResult> LoginDoctor(Login login, CancellationToken cancellationToken)
        {
            var response = await doctorService.LoginDoctor(login, cancellationToken);
            if (response.Success)
            {
                return RedirectToAction("Index", "Doctor");
            }
            return View(login);
        }
        [HttpGet]
        public async Task<IActionResult> LoginDoctor(CancellationToken cancellationToken)
        {
            return View();
        }
    }
}
