using static System.Collections.Specialized.BitVector32;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Second_Highest_Number
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers= { 4, 2, 3, 1 };
            int first = int.MinValue;
            int second = int.MinValue;

            foreach (int num in numbers)
            {
                if (num > first)
                {
                    second= first;
                    first = num;
                }
                else if (num > second && num != first)
                {
                    second = num;
                }
            }
            Console.WriteLine("Second Highest Number: "+second);
            
            // Time : O(n) | Space : O(1)

            //=================================================================



            //=================================================================

            int? secondHighestLINQ = numbers.Distinct()
                                        .OrderByDescending(n => n)
                                        .Skip(1)
                                        .Cast<int?>()
                                        .FirstOrDefault();

            Console.WriteLine("Second Highest Number: " + secondHighestLINQ);

            //LINQ Chain : Time : O(n log n) | Space : O(n)

            /*
             * Interview Note:
             * State both complexities and mention that while LINQ is cleaner to read,
             * the single-pass foreach loop is optimal because it avoids sorting
             * and extra memory allocations.
             */
            Console.ReadLine();


        }
    }
}
