using System.ComponentModel.DataAnnotations;

namespace Hospital_Management_System.Models
{
    public class Patient
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string? PatientName { get; set; }

        [Range(0, 120)]
        public int Age { get; set; }

        [StringLength(20)]
        public string? Gender { get; set; }

        [StringLength(20)]
        public string? Phone { get; set; }

        [StringLength(100)]
        public string? Disease { get; set; }

        [StringLength(100)]
        public string? Doctor { get; set; }

        [DataType(DataType.Date)]
        public DateTime AdmissionDate { get; set; } = DateTime.Today;

        [StringLength(30)]
        public string? Status { get; set; }
    }
}
