using System;

namespace MathOperationApp
{
    // Define a class named Calculator
    class Calculator
    {
        // Void method that takes two integers as parameters
        // It multiplies the first integer by 2 and displays the second integer
        public void PerformOperation(int num1, int num2)
        {
            int result = num1 * 2;            // Multiply the first number by 2
            Console.WriteLine("Result: " + result);   // Display the result of the operation
            Console.WriteLine("Second number: " + num2); // Display the second integer
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Instantiate the Calculator class
            Calculator calc = new Calculator();

            // Call the PerformOperation method with positional arguments
            calc.PerformOperation(5, 10);

            // Call the PerformOperation method with named parameters
            calc.PerformOperation(num1: 7, num2: 14);

            // Keep console window open until user presses a key
            Console.ReadKey();
        }
    }
}
