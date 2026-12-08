using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement
{
    class Football : Employee
    {
        public int DefendingScore { get; set; }
        public int PlaymakingScore { get; set; }
        public int AttackingScore { get; set; }

        public string PlayerRole()
        {
            if (DefendingScore >= (int)ScoreThreshold.Low && DefendingScore <= (int)ScoreThreshold.AboveAverage &&
                PlaymakingScore >= (int)ScoreThreshold.Low && PlaymakingScore <= (int)ScoreThreshold.AboveAverage &&
                AttackingScore >=(int)ScoreThreshold.Elite && AttackingScore <= (int)ScoreThreshold.Maximum)
            {
                return "Scorer/Finisher";
            }

            else if (DefendingScore >= (int)ScoreThreshold.BelowAverage && DefendingScore <= (int)ScoreThreshold.Good &&
                     PlaymakingScore >= (int)ScoreThreshold.Good && PlaymakingScore <= (int)ScoreThreshold.Elite &&
                     AttackingScore >= (int)ScoreThreshold.VeryGood && AttackingScore <= (int)ScoreThreshold.Maximum)
            {
                return "Winger";
            }

            else if (DefendingScore >= (int)ScoreThreshold.Low && DefendingScore <= (int)ScoreThreshold.AboveAverage &&
                     PlaymakingScore >= (int)ScoreThreshold.Excellent && PlaymakingScore <= (int)ScoreThreshold.Maximum &&
                     AttackingScore >= (int)ScoreThreshold.Medium && AttackingScore <= (int)ScoreThreshold.Excellent)
            {
                return "Creative Playmaker";
            }

            else if (DefendingScore >= (int)ScoreThreshold.High && DefendingScore <= (int)ScoreThreshold.Elite &&
                     PlaymakingScore >= (int)ScoreThreshold.AboveAverage && PlaymakingScore <= (int)ScoreThreshold.Excellent &&
                     AttackingScore >= (int)ScoreThreshold.AboveAverage && AttackingScore <= (int)ScoreThreshold.Excellent)
            {
                return "Box-to-Box Midfielder";
            }
            else if (DefendingScore >= (int)ScoreThreshold.AboveAverage && DefendingScore <= (int)ScoreThreshold.VeryGood &&
                    PlaymakingScore >= (int)ScoreThreshold.AboveAverage && PlaymakingScore <= (int)ScoreThreshold.Excellent &&
                    AttackingScore >= (int)ScoreThreshold.AboveAverage && AttackingScore <= (int)ScoreThreshold.Excellent)
            {
                return "Central Midfielder";
            }
            else if (DefendingScore >= (int)ScoreThreshold.Excellent && DefendingScore <= (int)ScoreThreshold.Maximum &&
                     PlaymakingScore >= (int)ScoreThreshold.AboveAverage && PlaymakingScore <= (int)ScoreThreshold.Excellent &&
                     AttackingScore >= (int)ScoreThreshold.Low && AttackingScore <= (int)ScoreThreshold.Medium)
            {
                return "Defensive Midfielder";
            } 

            else if (DefendingScore >= (int)ScoreThreshold.Elite && DefendingScore <= (int)ScoreThreshold.Maximum &&
                 PlaymakingScore >= (int)ScoreThreshold.Low && PlaymakingScore <= (int)ScoreThreshold.Good &&
                 AttackingScore >= (int)ScoreThreshold.Low && AttackingScore <= (int)ScoreThreshold.Average)
            {
                return "Center Back";
            }

            else if (DefendingScore >= (int)ScoreThreshold.VeryGood && DefendingScore <= (int)ScoreThreshold.Elite &&
                     PlaymakingScore >= (int)ScoreThreshold.Medium && PlaymakingScore <= (int)ScoreThreshold.VeryGood &&
                     AttackingScore >= (int)ScoreThreshold.Average && AttackingScore <= (int)ScoreThreshold.High)
            {
                return "Full Back";
            }
            else
            {
                return "Goalkeeper";
            }
        }

        public void Display()
        {
            DisplayEmployee();
            Console.WriteLine($"\n{EmployeeName} plays Football.");
            Console.WriteLine($"\n{EmployeeName} is a {PlayerRole()}.");
        }
    }
}
