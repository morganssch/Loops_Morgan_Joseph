namespace Loops_Morgan_Joseph
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Input string
            Console.Write("Enter a sentence: "); // Prompt the user to enter a sentence
            string sentence = Console.ReadLine(); // Read the input sentence from the console

            int spaceCount = CountSpaces(sentence); // Call the method to count spaces in the input sentence

            Console.WriteLine($"\"{sentence}\" has {spaceCount} space(s)."); // Output the original sentence and the number of spaces it contains

            // Input number
            Console.Write("\nEnter a whole number: "); // Prompt the user to enter a whole number
            string numberInput = Console.ReadLine(); // Read the input number as a string from the console

            int digitSum = SumDigits(numberInput); // Call the method to sum the digits in the input number

            Console.WriteLine($"The sum of the digits in {numberInput} is {digitSum}."); // Output the original number and the sum of its digits
        }

        // Method to count spaces in a string
        static int CountSpaces(string input) // Define a method that takes a string as input and returns the count of spaces in it
        {
            int count = 0; // Initialize a counter variable to keep track of the number of spaces

            foreach (char c in input) // Iterate through each character in the input string
            {
                if (c == ' ') // Check if the current character is a space
                {
                    count++; // If it is a space, increment the counter
                }
            }

            return count; // Return the total count of spaces found in the input string
        }

        // Method to sum digits using Char.GetNumericValue
        static int SumDigits(string number) // Define a method that takes a string as input and returns the sum of its digits
        {
            int sum = 0; // Initialize a variable to keep track of the sum of the digits

            foreach (char c in number) //   Iterate through each character in the input string
            {
                if (char.IsDigit(c)) // Check if the current character is a digit
                {
                    sum += (int)Char.GetNumericValue(c); // If it is a digit, convert it to its numeric value using Char.GetNumericValue and add it to the sum
                }
            }

            return sum; // Return the total sum of the digits found in the input string
        }
        }
}
