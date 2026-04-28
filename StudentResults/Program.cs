//Created by Michelangelo
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentResults
{
    internal class Program
    {
        private static double mark1, mark2, mark3;
        static void Main(string[] args)
        {
            Console.Write("Enter student name: ");
            string studentName = Console.ReadLine(); //reading student name

            Console.Write("Enter mark for Subject 1: ");
            while (!double.TryParse(Console.ReadLine(), out mark1)) //mark one with validation
            {
                Console.Write("Invalid input. Enter a numeric mark for Subject 1: ");
            }

            Console.Write("Enter mark for Subject 2: ");
            while (!double.TryParse(Console.ReadLine(), out mark2)) //mark 2 with validation
            {
                Console.Write("Invalid input. Enter a numeric mark for Subject 2: ");
            }

            Console.Write("Enter mark for Subject 3: ");
            while (!double.TryParse(Console.ReadLine(), out mark3)) //mark 3 with validation
            {
                Console.Write("Invalid input. Enter a numeric mark for Subject 3: ");
            }

            double total = mark1 + mark2 + mark3; //sum of marks
            double average = total / 3.0; //average of marks
            string result = average >= 40.0 ? "Pass" : "Fail"; //pass or fail

            //Students results output
            Console.WriteLine("\n===== STUDENT RESULTS ====="); 
            Console.WriteLine("Student Name: " + studentName);
            Console.WriteLine("Total Marks: " + total);
            Console.WriteLine("Average Marks: " + average.ToString("F2"));
            Console.WriteLine("Result: " + result);
            Console.WriteLine("Result Issued At: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")); //Time and date

            Console.WriteLine("\nPress any key to exit..."); //waits for user before closing the console
            Console.ReadKey();
        }
    }
}
