using System;

class Program
{
    static void Main(string[] args)
    {
        int option = 0;
        Manage mange = new Manage();

        do
        {
            option = mange.menu();

            if (option == 1)
            {
                mange.CraeteNewGoal();
            }

            if (option == 2)
            {
                mange.ListGoals();

            }

            if (option == 3)
            {
                mange.SaveGoalList();

            }

            if (option == 4)
            {
                mange.LoadGoalist();

            }

            if (option == 5)
            {
                mange.RecordGoal();

            }






        } while (option != 6);












    }
}