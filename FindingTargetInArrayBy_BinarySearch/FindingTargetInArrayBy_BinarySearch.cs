namespace FindingTargetInArrayBy_BinarySearch
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 5, 3, 1, 2, 4 };
            Array.Sort(numbers); //for binary Search array should be sorted first --> {1,2,3,4,5} becomes
            int target = 5;

            int left = 0;
            int right = numbers.Length - 1;

            bool isFoundTarget = false;

            //By using Binary Search
            while (left <= right)
            {
                int middle=left+(right-left)/2;

                if (numbers[middle] == target)
                {
                    isFoundTarget = true;
                    break;
                }
                else if (numbers[middle]<target) 
                {
                    left = middle + 1;
                }
                else
                {
                    right = middle - 1;
                }
                
            }
            if (isFoundTarget)
            {
                Console.WriteLine("Target " + target + " is available at array index: " + isFoundTarget);
                // Output: Target 5 is available at array index: 4
            }
            else
            {
                Console.WriteLine("Target " + target + " is not available in the array.");
            }
            //Time : O(n \log n) | O(\log n) --> Array.Sort() runs IntroSort in $O(n \log n)$ time and $O(\log n)$ internal stack space, which outweighs the $O(\log n)$ search.


            //============================================================================================================================

            
            bool isFoundLINQ = numbers.Contains(target);
            // Alternative with predicate: bool isFoundLINQ = numbers.Any(n => n == target);

            Console.WriteLine(isFoundLINQ
                ? "LINQ: Target " + target + " is available in the array."
                : "LINQ: Target " + target + " is not available in the array.");
            // 1. LINQ Boolean Check (Matches your bool isFoundTarget)
            // Time: O(n) | Space: O(1) — does NOT require sorting first
            // ============================================================================================================================


            Console.ReadLine();
        }
    }
}
