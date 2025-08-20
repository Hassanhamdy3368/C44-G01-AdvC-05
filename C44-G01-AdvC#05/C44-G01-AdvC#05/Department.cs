using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_AdvC_05
{

    class Department
    {
        public int DeptID { get; set; }
        public string DeptName { get; set; }

        private List<Employee> Staff = new List<Employee>();

        public void AddStaff(Employee e)
        {
            Staff.Add(e);

            e.EmployeeLayOff += RemoveStaff;
        }

        public void RemoveStaff(object sender, EmployeeLayOffEventArgs e)
        {
            Employee emp = sender as Employee;

            if (Staff.Contains(emp))
            {
                Staff.Remove(emp);
                Console.WriteLine($"Employee #{emp.EmployeeID} removed from department {DeptName} due to: {e.Cause}");
            }
        }
    }

}
