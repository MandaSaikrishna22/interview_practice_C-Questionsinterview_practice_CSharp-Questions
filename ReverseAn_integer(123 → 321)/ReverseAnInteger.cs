
namespace ReverseAnInteger
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number = 123;// Output: 321

            int reverseNum = 0;

            while (number != 0)
            {
                int remainder = number % 10; // Extracts the last digit (remainder)
                number = number / 10;       // Removes the last digit (quotient)

                reverseNum = (reverseNum * 10) + remainder;
            }
            Console.WriteLine("Reverse of an given Integer : "  + reverseNum);

            //Time: O(logbase{10} n) (one step per digit) | Space: O(1)

            //==========================================================================================================

            int numberLINQ = 123;// Output: 321

            string reversedDigitsLINQ = new string(
                Math.Abs((long)numberLINQ) // Cast to long first so Math.Abs(int.MinValue) does not throw OverflowException
                    .ToString()
                    .Reverse()
                    .ToArray());

            Console.WriteLine("Reverse of an given Integer by LINQ : " + reversedDigitsLINQ);

            //Time: O(logbase{10} n) | Space: $O(logbase{10}n) (allocates character buffers and a string)
        }
    }
}
