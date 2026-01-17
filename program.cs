using System.Security.Cryptography.X509Certificates;
using static System.Runtime.InteropServices.JavaScript.JSType;

internal class Program
{
    private static void Main(string[] args)
    {
        //Getting the amount of simulated rolls
        System.Console.WriteLine("Welcome to the dice throwing simulator!" + Environment.NewLine + Environment.NewLine + "How many dice rolls would you like to simulate?");
        int DiceRolls = int.Parse(Console.ReadLine());

        //Creating Dice


        
        int[] Rolls = new int[11];
        Random rand = new Random();
        for (int i = 0; i < DiceRolls; i++)
        {
            //get both dice
        
            int Dice1 = rand.Next(1, 7);
            int Dice2 = rand.Next(1, 7);
            int total = Dice1 + Dice2;
            // add them together and then add one to the values
            Rolls[total-2] ++;
        }

        System.Console.WriteLine("DICE ROLLING SIMULATION RESULTS" + Environment.NewLine + "Each \"*\" represents 1% of the total number of rolls." + Environment.NewLine + "Total number of rolls =" + DiceRolls + Environment.NewLine);
        for (int i = 0; i < Rolls.Length; i++)
        {
            int diceTotal = i + 2;
            int percent = Rolls[i] * 100 / DiceRolls;
            // Because the smallest it can start at is 12
            Console.Write(diceTotal + ": ");

            // inner loop will print stars based on Rolls[i]
            for (int j = 0; j < percent; j++)
            {
                Console.Write("*");
            }
            System.Console.WriteLine();
        }



    }

}
