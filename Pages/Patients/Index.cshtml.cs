using Hospital_Management_System.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Hospital_Management_System.Pages.Patients
{
    public class IndexModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public IndexModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public List<Patient> Patients { get; set; } = new();

        public void OnGet()
        {
            string cs = _configuration.GetConnectionString("DefaultConnection")!;

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string query = "SELECT * FROM dbo.patients ORDER BY Id DESC";
            using SqlCommand cmd = new SqlCommand(query, con);
            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Patients.Add(new Patient
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    PatientName = reader["PatientName"] as string,
                    Age = Convert.ToInt32(reader["Age"]),
                    Gender = reader["Gender"] as string,
                    Phone = reader["Phone"] as string,
                    Disease = reader["Disease"] as string,
                    Doctor = reader["Doctor"] as string,
                    AdmissionDate = Convert.ToDateTime(reader["AdmissionDate"]),
                    Status = reader["Status"] as string
                });
            }
        }
    }
}
