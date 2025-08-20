using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_AdvC_05
{


    class Club
    {
        public int ClubID { get; set; }
        public string ClubName { get; set; }

        private List<Employee> Members = new List<Employee>();

        public void AddMember(Employee e)
        {
            Members.Add(e);

            e.EmployeeLayOff += RemoveMember;
        }

        public void RemoveMember(object sender, EmployeeLayOffEventArgs e)
        {
            Employee emp = sender as Employee;

            if (e.Cause == LayOffCause.VacationStock)
            {
                if (Members.Contains(emp))
                {
                    Members.Remove(emp);
                    Console.WriteLine($"Employee #{emp.EmployeeID} removed from club {ClubName} due to: {e.Cause}");
                }
            }
            else
            {
                Console.WriteLine($"Employee #{emp.EmployeeID} NOT removed from club {ClubName} (cause: {e.Cause})");
            }
        }
    }

}
