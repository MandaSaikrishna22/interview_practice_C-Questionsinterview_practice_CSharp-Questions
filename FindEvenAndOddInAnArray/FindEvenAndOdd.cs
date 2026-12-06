namespace FindEvenAndOdd
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 10, 15, 22, -3, 8, 7 };

            var loopEvens = new List<int>();
            var loopOdds = new List<int>();

            foreach (int num in numbers)
            {
                if (num % 2 == 0)
                {
                    loopEvens.Add(num);
                }
                else
                {
                    loopOdds.Add(num);
                }
            }

            Console.WriteLine("Loop - Even: " + string.Join(", ", loopEvens)); // Output: 10, 22, 8
            Console.WriteLine("Loop - Odd:  " + string.Join(", ", loopOdds));  // Output: 15, -3, 7
            // 1. Traditional Single-Pass Loop (Baseline Comparison)
            // Time: O(n) | Space: O(n)


            //================================================================================================================================


            List<int> evenNumbers = numbers.Where(n => n % 2 == 0).ToList();
            List<int> oddNumbers = numbers.Where(n => n % 2 != 0).ToList();

            Console.WriteLine("LINQ Where - Even: " + string.Join(", ", evenNumbers)); // Output: 10, 22, 8
            Console.WriteLine("LINQ Where - Odd:  " + string.Join(", ", oddNumbers));  // Output: 15, -3, 7

            // 1. LINQ Where() Approach (Most Common & Readable)
            // Time: O(n) | Space: O(n)

            Console.ReadLine();

        }
    }
}
