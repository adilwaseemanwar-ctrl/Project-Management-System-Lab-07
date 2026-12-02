using Hospital_Management_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Hospital_Management_System.Pages.Patients
{
    public class DeleteModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public DeleteModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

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

        public IActionResult OnPost(int id)
        {
            string cs = _configuration.GetConnectionString("DefaultConnection")!;

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string query = "DELETE FROM dbo.patients WHERE Id = @Id";
            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", id);

            int rows = cmd.ExecuteNonQuery();
            if (rows == 0)
                return NotFound();

            return RedirectToPage("Index");
        }
    }
}
