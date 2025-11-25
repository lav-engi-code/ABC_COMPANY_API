using Microsoft.VisualBasic.FileIO;

namespace ABC_COMPANY_API.Modals
{
    public class Employee_Data
    {
        public int employee_Id { get; set; }
        public string? employee_Name { get; set; }
        public string? employee_Gender { get; set; }
        public int employee_Age { get; set; }
        public string? employee_Address { get; set; }
        public string? employee_Department { get; set; }
        public int employee_Joining_Year { get; set; }
        public int employee_Salary { get; set; }
    }
}
