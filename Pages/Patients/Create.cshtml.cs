using Hospital_Management_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Hospital_Management_System.Pages.Patients
{
    public class CreateModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public CreateModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [BindProperty]
        public Patient Patient { get; set; } = new();

        public void OnGet()
        {
            Patient.AdmissionDate = DateTime.Today;
            Patient.Status = "Admitted";
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            string cs = _configuration.GetConnectionString("DefaultConnection")!;

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string query = @"
                INSERT INTO dbo.patients
                (PatientName, Age, Gender, Phone, Disease, Doctor, AdmissionDate, Status)
                VALUES
                (@PatientName, @Age, @Gender, @Phone, @Disease, @Doctor, @AdmissionDate, @Status)";

            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@PatientName", (object?)Patient.PatientName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Age", Patient.Age);
            cmd.Parameters.AddWithValue("@Gender", (object?)Patient.Gender ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Phone", (object?)Patient.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Disease", (object?)Patient.Disease ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Doctor", (object?)Patient.Doctor ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@AdmissionDate", Patient.AdmissionDate.Date);
            cmd.Parameters.AddWithValue("@Status", (object?)Patient.Status ?? DBNull.Value);

            cmd.ExecuteNonQuery();
            return RedirectToPage("Index");
        }
    }
}
