
using System.ComponentModel.DataAnnotations;

namespace MVC_WebApp.DTOs
{
    public class    AddDoctor
    {
        [Required(ErrorMessage = "Doctor name is required")]
        [StringLength(100)]
        public string FullName { get; set; }

        public string Email { get; set; }
        public string Password { get; set; }

        [Required(ErrorMessage = "Specialization is required")]
        [StringLength(50)]
        public string Specialization { get; set; }

        [Required(ErrorMessage = "Consultation fee is required")]
        [Range(0.01, 99999999.99,
            ErrorMessage = "Fee must be greater than zero")]
        public decimal ConsultationFee { get; set; }

        public bool IsAvailable { get; set; } = true;
    }
}
