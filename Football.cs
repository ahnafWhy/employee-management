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
            if (DefendingScore >= 40 && DefendingScore <= 65 &&
                PlaymakingScore >= 40 && PlaymakingScore <= 65 &&
                AttackingScore >= 85 && AttackingScore <= 100)
            {
                return "Scorer/Finisher";
            }

            else if (DefendingScore >= 45 && DefendingScore <= 70 &&
                     PlaymakingScore >= 70 && PlaymakingScore <= 90 &&
                     AttackingScore >= 80 && AttackingScore <= 100)
            {
                return "Winger";
            }

            else if (DefendingScore >= 40 && DefendingScore <= 65 &&
                     PlaymakingScore >= 85 && PlaymakingScore <= 100 &&
                     AttackingScore >= 60 && AttackingScore <= 85)
            {
                return "Creative Playmaker";
            }

            else if (DefendingScore >= 75 && DefendingScore <= 95 &&
                     PlaymakingScore >= 65 && PlaymakingScore <= 85 &&
                     AttackingScore >= 65 && AttackingScore <= 85)
            {
                return "Box-to-Box Midfielder";
            }
            else if (DefendingScore >= 65 && DefendingScore <= 80 &&
                    PlaymakingScore >= 65 && PlaymakingScore <= 85 &&
                    AttackingScore >= 65 && AttackingScore <= 85)
            {
                return "Central Midfielder";
            }
            else if (DefendingScore >= 85 && DefendingScore <= 100 &&
                     PlaymakingScore >= 65 && PlaymakingScore <= 85 &&
                     AttackingScore >= 30 && AttackingScore <= 60)
            {
                return "Defensive Midfielder";
            } 

            else if (DefendingScore >= 90 && DefendingScore <= 100 &&
                 PlaymakingScore >= 40 && PlaymakingScore <= 70 &&
                 AttackingScore >= 20 && AttackingScore <= 50)
            {
                return "Center Back";
            }

            else if (DefendingScore >= 80 && DefendingScore <= 95 &&
                     PlaymakingScore >= 60 && PlaymakingScore <= 80 &&
                     AttackingScore >= 50 && AttackingScore <= 75)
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
