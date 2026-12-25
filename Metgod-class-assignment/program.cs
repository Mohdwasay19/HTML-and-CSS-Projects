
using System;

namespace ConsoleApp
{
    // Create a class to hold our mathematical operation method.
    public class MathOperations
    {
        // Create a void method that accepts two integer parameters.
        // The first parameter is used for a math operation.
        // The second parameter is displayed on the screen.
        public void PerformOperation(int firstNumber, int secondNumber)
        {
            // Multiply the first integer by 2 and store the result.
            int result = firstNumber * 2;

            // Display the result of the mathematical operation.
            Console.WriteLine("First number multiplied by 2: " + result);

            // Display the second integer passed into the method.
            Console.WriteLine("Second number: " + secondNumber);
        }
    }

    // Define the main program class.
    class Program
    {
        // Main is the entry point of the console application.
        static void Main(string[] args)
        {
            // Instantiate (create an object of) the MathOperations class.
            MathOperations math = new MathOperations();

            // Call the method using positional arguments.
            // The first argument is 10 and the second argument is 20.
            math.PerformOperation(10, 20);

            // Add a blank line to separate the two method calls.
            Console.WriteLine();

            // Call the same method using named arguments.
            // Naming the parameters makes it clear which value goes where.
            math.PerformOperation(firstNumber: 5, secondNumber: 15);

            // Keep the console window open until the user presses a key.
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
