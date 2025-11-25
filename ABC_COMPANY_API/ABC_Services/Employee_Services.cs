using ABC_COMPANY_API.Modals;
using Azure;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ABC_COMPANY_API.ABC_Services
{
    public class Employee_Services
    {
        private readonly IConfiguration _configuration;
        private readonly SqlConnection sqlConnection;
        private readonly ILogger<Employee_Services> _logger;


        public Employee_Services(IConfiguration configuration, ILogger<Employee_Services> logger)
        {
            _configuration = configuration;
            _logger = logger;
            this.sqlConnection = new SqlConnection(_configuration.GetConnectionString("Employee_API").ToString());

            
        }
        

        public IResult AddEmployeeMethod(Employee_Data Ed)
        {
            //_logger.LogWarning("AddEmployeeMethod Has Been Called");
            //_logger.LogInformation("AddEmployeeMethod Has Been Completed");
            sqlConnection.Open();
            string quar = "INSERT INTO Employee_Details(Employee_Id, Employee_Name, Employee_Age, Employee_Address, Employee_Salary, Employee_Department, Employee_Joining_Year,Employee_Gender) VALUES(" + Ed.employee_Id + ", '" + Ed.employee_Name + "', " + Ed.employee_Age + ", '" + Ed.employee_Address + "', " + Ed.employee_Salary + ", '" + Ed.employee_Department + "', " + Ed.employee_Joining_Year + ", '" + Ed.employee_Gender + "')";
            SqlCommand sqlCommand = new SqlCommand(quar, sqlConnection);
            sqlCommand.CommandType = CommandType.Text;
            int r = sqlCommand.ExecuteNonQuery();
            sqlConnection.Close();
            return Results.Ok();
        }

        public List<Employee_Data> GetEmployeeMethod()
        {
            SqlDataAdapter sq = new SqlDataAdapter("SELECT * FROM Employee_Details", sqlConnection);
            DataTable dataTable = new DataTable();
            sq.Fill(dataTable);
            _logger.LogWarning("GetEmployeeMethod Has Been Called");
            List<Employee_Data> employees = new List<Employee_Data>();
            foreach (DataRow row in dataTable.Rows)
            {
                employees.Add(new Employee_Data
                {
                    employee_Id = Convert.ToInt32(row["Employee_Id"]),
                    employee_Name = Convert.ToString(row["Employee_Name"]),
                    employee_Age = Convert.ToInt32(row["Employee_Age"]),
                    employee_Gender = Convert.ToString(row["Employee_Gender"]),
                    employee_Address = Convert.ToString(row["Employee_Address"]),
                    employee_Department = Convert.ToString(row["Employee_Department"]),
                    employee_Joining_Year = Convert.ToInt32(row["Employee_Joining_Year"]),
                    employee_Salary = Convert.ToInt32(row["Employee_Salary"])
                });
            }
            _logger.LogInformation("GetEmployeeMethod Has Been Completed");
            return employees;

        }

        public async Task<Employee_Data> GetEmployeeById(int empid)
        {
            SqlDataAdapter sq = new SqlDataAdapter($"SELECT * FROM Employee_Details Where Employee_Id = {empid}", sqlConnection);
            DataTable dataTable = new DataTable();
            sq.Fill(dataTable);

            Employee_Data employ = new Employee_Data();
            List<Employee_Data> employeeDetails = new List<Employee_Data>();

            employeeDetails = dataTable.AsEnumerable().Select(row => new Employee_Data
            {
                employee_Id = Convert.ToInt32(row["Employee_Id"]),
                employee_Name = Convert.ToString(row["Employee_Name"]),
                employee_Age = Convert.ToInt32(row["Employee_Age"]),
                employee_Gender = Convert.ToString(row["Employee_Gender"]),
                employee_Address = Convert.ToString(row["Employee_Address"]),
                employee_Department = Convert.ToString(row["Employee_Department"]),
                employee_Joining_Year = Convert.ToInt32(row["Employee_Joining_Year"]),
                employee_Salary = Convert.ToInt32(row["Employee_Salary"])
            }).ToList();
            return employeeDetails.FirstOrDefault();

        }

        public void UpdateEmployeeMethod(Employee_Data Sds)
        {
            sqlConnection.Open();
            string quar = "UPDATE Employee_Details SET Employee_Name = '" + Sds.employee_Name + "', Employee_Age = " + Sds.employee_Age + " ,Employee_Address = '" + Sds.employee_Address + "' ,Employee_Salary = " + Sds.employee_Salary + ",Employee_Department = '" + Sds.employee_Department + "' ,Employee_Joining_Year = '" + Sds.employee_Joining_Year + "' ,Employee_Gender = '" + Sds.employee_Gender + "' WHERE  Employee_Id = " + Sds.employee_Id;
            SqlCommand sqlCommand = new SqlCommand(quar, sqlConnection);
            sqlCommand.CommandType = CommandType.Text;
            int r = sqlCommand.ExecuteNonQuery();
            sqlConnection.Close();
        }
        public void UpdateEmployeeMethodById(Employee_Data Sds)
        {
            sqlConnection.Open();
            string quar = "UPDATE Employee_Details SET Employee_Name = '" + Sds.employee_Name + "', Employee_Age = " + Sds.employee_Age + " ,Employee_Address = '" + Sds.employee_Address + "' ,Employee_Salary = " + Sds.employee_Salary + ",Employee_Department = '" + Sds.employee_Department + "' ,Employee_Joining_Year = '" + Sds.employee_Joining_Year + "' ,Employee_Gender = '" + Sds.employee_Gender + "' WHERE  Employee_Id = " + Sds.employee_Id;
            SqlCommand sqlCommand = new SqlCommand(quar, sqlConnection);
            sqlCommand.CommandType = CommandType.Text;
            int r = sqlCommand.ExecuteNonQuery();
            sqlConnection.Close();
        }

        public void DeleteEmployeeMethod(int id)
        {
            sqlConnection.Open();
            string quar = " DELETE FROM Employee_Details WHERE Employee_Id = " + id;
            SqlCommand sqlCommand = new SqlCommand(quar, sqlConnection);
            sqlCommand.CommandType = CommandType.Text;
            int r = sqlCommand.ExecuteNonQuery();
            sqlConnection.Close();
        }
    }
}
