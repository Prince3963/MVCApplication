using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_WebApp.Models
{
    public class Doctor
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        [Required]
        [StringLength(50)]
        public string Specialization { get; set; }

        [Range(0.01, 99999999.99)]
        [Column(TypeName = "decimal(10, 2)")]
        public Decimal ConsultationFee { get; set; }

        public bool IsAvailable { get; set; } = true;

        //Navigation Property
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
