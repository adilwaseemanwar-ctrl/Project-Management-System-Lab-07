using Hospital_Management_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Hospital_Management_System.Pages.Patients
{
    public class EditModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public EditModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [BindProperty]
        public Patient Patient { get; set; } = new();

        public IActionResult OnGet(int id)
        {
            string cs = _configuration.GetConnectionString("DefaultConnection")!;

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string query = "SELECT * FROM dbo.patients WHERE Id = @Id";
            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", id);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (!reader.Read())
                return NotFound();

            Patient = new Patient
            {
                Id = (int)reader["Id"],
                PatientName = reader["PatientName"] as string,
                Age = Convert.ToInt32(reader["Age"]),
                Gender = reader["Gender"] as string,
                Phone = reader["Phone"] as string,
                Disease = reader["Disease"] as string,
                Doctor = reader["Doctor"] as string,
                AdmissionDate = Convert.ToDateTime(reader["AdmissionDate"]),
                Status = reader["Status"] as string
            };

            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            string cs = _configuration.GetConnectionString("DefaultConnection")!;

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string query = @"
                UPDATE dbo.patients SET
                    PatientName = @PatientName,
                    Age = @Age,
                    Gender = @Gender,
                    Phone = @Phone,
                    Disease = @Disease,
                    Doctor = @Doctor,
                    AdmissionDate = @AdmissionDate,
                    Status = @Status
                WHERE Id = @Id";

            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", Patient.Id);
            cmd.Parameters.AddWithValue("@PatientName", (object?)Patient.PatientName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Age", Patient.Age);
            cmd.Parameters.AddWithValue("@Gender", (object?)Patient.Gender ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Phone", (object?)Patient.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Disease", (object?)Patient.Disease ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Doctor", (object?)Patient.Doctor ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@AdmissionDate", Patient.AdmissionDate.Date);
            cmd.Parameters.AddWithValue("@Status", (object?)Patient.Status ?? DBNull.Value);

            int rows = cmd.ExecuteNonQuery();
            if (rows == 0)
                return NotFound();

            return RedirectToPage("Index");
        }
    }
}
