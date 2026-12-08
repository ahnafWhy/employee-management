using EmployeeManagement;
using System;

class Program
{
    static void Main(string[] args)
    {
        Cricket EmployeeCricket = new Cricket()
        {
            EmployeeId = 19,
            EmployeeName = "Naba",
            _EmployeeAge = 31,

            BattingScore = 73,
            BowlingScore = 82,
            FieldingScore = 80
        };

        Football EmployeeFootball = new Football()
        {
            EmployeeId = 28,
            EmployeeName = "Arafat",
            _EmployeeAge = 27,

            DefendingScore = 74,
            AttackingScore = 79,
            PlaymakingScore = 73,
        };

        EmployeeCricket.Display();
        Console.WriteLine("\n-------------------------------\n");
        EmployeeFootball.Display();
    }
}