using EmployeeManagement;
using System;

class Program
{
    static void Main(string[] args)
    {
        Cricket emp_crick = new Cricket()
        {
            EmployeeId = 19,
            EmployeeName = "Naba",
            Employee_Age = 31,

            BattingScore = 73,
            BowlingScore = 82,
            FieldingScore = 70
        };

        Football emp_foot = new Football()
        {
            EmployeeId = 28,
            EmployeeName = "Arafat",
            Employee_Age = 27,

            DefendingScore = 74,
            AttackingScore = 79,
            PlaymakingScore = 73,
        };

        emp_crick.Display();
        Console.WriteLine("\n-------------------------------");
        emp_foot.Display();
    }
}