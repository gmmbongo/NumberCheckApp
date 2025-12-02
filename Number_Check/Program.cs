// See https://aka.ms/new-console-template for more information
// Author: Glodi Mbongo
// This program checks if a given number is even or odd. Also if it is a small, medium, or large number.
// It prompts the user to enter a number and then displays the result.

using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Would you like to run the number program? (Y/N)");

        if (ShouldRun())
        {
            RunProgram();
        }
        

        bool ShouldRun()
        {
            string answer = Console.ReadLine();
            return answer.ToLower() == "y";
        }

        void RunProgram()
        {
            int[] numbers = { 4, 9, 15, 2, 22, 13 };

            bool again = true;

            while (again)
            {
                Console.WriteLine("\n=== Number Evaluation ===");

                for (int i = 0; i < numbers.Length; i++)
                {
                    int num = numbers[i];

                    string size = CheckNumber(num);

                    Console.WriteLine("Number: " + num + " --> " + size);

                    switch (num % 2)
                    {
                        case 0:
                            Console.WriteLine("This number is EVEN.\n");
                            break;
                        case 1:
                            Console.WriteLine("This number is ODD.\n");
                            break;
                    }
                }

                Console.WriteLine("Run again? (Y/N)");
                again = ShouldRun();
            }

            Console.WriteLine("Program finished.");
        }
    }

    static string CheckNumber(int value)
    {
        if (value < 10)
        {
            return "Small Number";
        }
        else if (value >= 10 && value < 20)
        {
            return "Medium Number";
        }
        else
        {
            return "Large Number";
        }
    }
}
