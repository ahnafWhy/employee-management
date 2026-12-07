using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement
{
    class Employee
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        private int? EmployeeAge;

        public int? Employee_Age
        {
            get
            {
                return EmployeeAge;
            }
            set
            {
                if(value.HasValue || value > 0)
                {
                    EmployeeAge = value;
                }
                else
                {
                    throw new ArgumentException("Set a valid age");
                }
            }
        }

        public void DisplayEmployee()
        {
            Console.WriteLine($"Employee ID: {EmployeeId}");
            Console.WriteLine($"Employee Name: {EmployeeName}");
            Console.WriteLine($"Employee Age: {Employee_Age}");
        }
    }
}