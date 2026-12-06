namespace SumOfTheDigits
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number = 123; //OUTPUT : 1 + 2 + 3 = 6
            int sum = 0;

            // 1. Optimal Mathematical Approach (Modulo & Division)
            while (number != 0)
            {
                int remainder = number % 10; // Extracts the last digit (remainder)
                number = number / 10;        // Removes the last digit (quotient)

                sum = sum + remainder;
            }
            // Time: O(log10 n) (one step per digit) | Space: O(1)

            Console.WriteLine(sum);

            //=================================================================================================

            int numberLINQ = 123; //OUTPUT : 1 + 2 + 3 = 6

            // 2. LINQ Approach (String + Character Subtraction)
            int sumLINQ = Math.Abs((long)numberLINQ)
                .ToString()
                .Sum(c => c - '0');

            // Time: O(log10 n) | Space: O(log10 n)

            Console.WriteLine($"LINQ Sum of {numberLINQ}:      {sumLINQ}"); // Output: 6

            //==================================================================================================

            int numberRecursive = 123; //OUTPUT : 1 + 2 + 3 = 6

            // 3. Recursive Approach
            int sumRecursive = SumOfDigitsRecursive(numberRecursive);
            Console.WriteLine($"Recursive Sum : {sumRecursive}"); // Output: 6

            // Time: O(log10 n) | Space: O(log10 n) (call stack frames)

            //===================================================================================================
        }
        public static int SumOfDigitsRecursive(int number)
        {
            if (number == 0)
            {
                return 0;
            }

            return (int)(number % 10) + SumOfDigitsRecursive(number / 10);
        }
    }
}
