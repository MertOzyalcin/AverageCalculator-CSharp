using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AverageCalc
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Bools
            bool isRightInput = false;

            List<int> numbers = new List<int>();

            // Numbers
            int total = 0; // Total summation of all numbers in List
            int totalNumbers = 0; // How many numbers user will enter
            int inpNum = 0; // List item

            Console.WriteLine("How many numbers do you want calculate of their averages?");

            while (isRightInput == false)
            {
                string userTotalInput = Console.ReadLine();

                if (int.TryParse(userTotalInput, out totalNumbers) && totalNumbers > 0) // Checking for is user enter 0 or word
                {
                    // Convertion Succesfull
                    isRightInput = true;
                }
                else
                {
                    Console.WriteLine("Please enter a valid number greater than 0");
                }
            }



            for (int i = 1; i <= totalNumbers; i++)
            {
                Console.WriteLine($"Please enter {i}. number");
                string numberInput = Console.ReadLine();

                if (int.TryParse(numberInput, out inpNum))
                {
                    numbers.Add(inpNum); // Adding to list
                }

                else
                {
                    Console.WriteLine("Please enter a valid number.");
                    i--; // If user enter a wrong input "i" must be decrease.
                }
            }

            foreach (int number in numbers)
            {
                total += number; // Sum all numbers
            }

            float average = (float)total / (float)totalNumbers; // Converting float for divide operator

            Console.WriteLine($"Average of numbers: {average:F2}");
        }
    }
}