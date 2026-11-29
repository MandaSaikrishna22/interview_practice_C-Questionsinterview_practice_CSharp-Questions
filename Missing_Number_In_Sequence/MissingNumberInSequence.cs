using System.Numerics;

namespace Missing_Number_In_Sequence
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 1, 2, 4, 5, 6 };

            // Since 1 number is missing, total expected count 'n' is Length + 1
            int n =numbers.Length+1;

            int actualSum = 0;
            int expectedSum = n * (n + 1) / 2;

            foreach (int num in numbers)
            {
                actualSum=actualSum + num;
            }
            int result = expectedSum - actualSum;

            Console.WriteLine("Missing Number: "+result);

            //Time: O(n) | Space: O(1)

            //================================================================

            int missingNumberLINQ = Enumerable.Range(1, n)
                                          .Except(numbers)
                                          .FirstOrDefault();

            Console.WriteLine("Missing number: " + missingNumberLINQ);


   //         Input array: numbers = { 1, 2, 4, 5, 6 } (Length = 5, so n = 6)
   //           │
   //           ▼  Enumerable.Range(1, 6)    ──► Generates the complete sequence(lazily)
   //              Expected: 1, 2, 3, 4, 5, 6
   //           │
   //           ▼  .Except(numbers)          ──► Loads { 1, 2, 4, 5, 6} into a HashSet,
   //               Checks 1->In HashSet(skip)     then returns items NOT in that HashSet
   //               Checks 2->In HashSet(skip)
   //               Checks 3->NOT in HashSet ──► Yields 3!
   //           │
   //           ▼  .FirstOrDefault()         ──► Grabs 3 and STOPS immediately
   //               Result: 3                   (Never even checks 4, 5, or 6)

            //Time: O(n) | Space: O(n)

            Console.ReadLine();

        }
    }
}
