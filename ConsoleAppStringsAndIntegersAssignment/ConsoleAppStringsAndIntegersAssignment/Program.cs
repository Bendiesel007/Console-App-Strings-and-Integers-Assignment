using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        //---CODE BELOW CONTAINS TRY/CATCH LOOP---//
        // Step 1: Create a list of integers
        List<int> numbers = new List<int> { 10, 20, 30, 40, 50 };

        Console.WriteLine("List of integers: " + string.Join(", ", numbers));

        // Step 2: Ask the user for a number to divide each number by
        Console.Write("Enter a number to divide each integer by: ");
        string? input = Console.ReadLine();

        try
        {
            // Step 3: Convert input to integer
            int divisor = int.Parse(input);

            // Step 4: Check for division by zero
            if (divisor == 0)
            {
                Console.WriteLine("Error: Division by zero is not allowed.");
                return; // Exit program
            }

            // Step 5: Loop through list and display results
            Console.WriteLine("\nResults:");
            foreach (int num in numbers)
            {
                double result = (double)num / divisor;
                Console.WriteLine($"{num} / {divisor} = {result}");
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: You must enter a valid number (integer).");
        }
        catch (OverflowException)
        {
            Console.WriteLine("Error: The number entered is too large.");
        }
        catch (Exception ex)
        {
            // Catch any unexpected errors
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}



//---CODE BELOW IS CREATED WITHOUT THE TRY/CATCH LOOP---/

//using System;
//using System.Collections.Generic;

//    class Program
//    {
//        static void Main(string[] args)
//        {
//            // Step 1: Create a list of integers
//            List<int> numbers = new List<int> { 10, 20, 30, 40, 50 };

//            Console.WriteLine("List of integers: " + string.Join(", ", numbers));

//            // Step 2: Ask the user for a number to divide each number in the list by
//            Console.Write("Enter a number to divide each integer by: ");
//            double divisor;

//            // Input validation
//            if (!double.TryParse(Console.ReadLine(), out divisor))
//            {
//                Console.WriteLine("Invalid input. Please enter a numeric value.");
//                return;
//            }

//            // Step 3: Handle division by zero
//            if (divisor == 0)
//            {
//                Console.WriteLine("Division by zero is not allowed.");
//                return;
//            }

//            // Step 4: Loop through the list and display results
//            Console.WriteLine("\nResults:");
//            foreach (int num in numbers)
//            {
//                double result = num / divisor;
//                Console.WriteLine($"{num} / {divisor} = {result}");
//            }

//            Console.WriteLine("\nPress any key to exit...");
//            Console.ReadKey();
//        }
//    }



