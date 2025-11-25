using ABC_COMPANY_API.Modals;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ABC_COMPANY_API.ABC_Services
{
    public class UserServices
    {
        private readonly IConfiguration _configuration;
        private readonly SqlConnection sqlConnection;

        public UserServices(IConfiguration configuration)
        {
            _configuration = configuration;
            this.sqlConnection = new SqlConnection(_configuration.GetConnectionString("Employee_API").ToString());

        }
        public async Task<List<Management_Data>> CheckUserMethod()
        {
            SqlDataAdapter sq = new SqlDataAdapter("SELECT * FROM UserDetails", sqlConnection);
            DataTable dataTable = new DataTable();
            sq.Fill(dataTable);

            List<Management_Data> user1 = new List<Management_Data>();
            foreach (DataRow row in dataTable.Rows)
            {
                user1.Add(new Management_Data
                {
                    password = row["Password"].ToString(),
                    userId = row["UserId"].ToString()
                });
            }

            return user1;
        }
    }
}
