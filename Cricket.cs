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
            if(BattingScore >= (int)ScoreThreshold.VeryGood && BowlingScore < (int)ScoreThreshold.Medium && FieldingScore >= (int)ScoreThreshold.Average)
            {
                return "a Batsman";
            }
            else if (BattingScore < (int)ScoreThreshold.Medium && BowlingScore >= (int)ScoreThreshold.VeryGood && FieldingScore >= (int)ScoreThreshold.Average)
            {
                return "a Bowler";
            }
            else if (BattingScore >= (int)ScoreThreshold.Good && BowlingScore >= (int)ScoreThreshold.Good && FieldingScore >= (int)ScoreThreshold.Average)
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
