using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement
{
    class Cricket : Employee
    {
        public int BattingScore { get; set; }
        public int BowlingScore { get; set; }
        public int FieldingScore { get; set; }

        public string PlayerRole()
        {
            if(BattingScore >= 80 && BowlingScore < 60 && FieldingScore >= 50)
            {
                return "a Batsman";
            }
            else if (BattingScore < 60 && BowlingScore >= 80 && FieldingScore >= 50)
            {
                return "a Bowler";
            }
            else if (BattingScore >= 70 && BowlingScore >= 70 && FieldingScore >= 50)
            {
                return "an All-rounder";
            }
            else
            {
                return "just an average player";
            }
        }

        public void Display()
        {
            DisplayEmployee();
            Console.WriteLine($"\n{EmployeeName} plays Cricket.");
            Console.WriteLine($"\n{EmployeeName} is {PlayerRole()}.");
        }
    }
}
