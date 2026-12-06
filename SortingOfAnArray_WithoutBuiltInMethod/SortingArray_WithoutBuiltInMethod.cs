namespace SortingArray_WithoutBuiltInMethod
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 5, 3, 1, 2, 4 }; // Output: 1 2 3 4 5

            //Bubble Sort gets its name from the way elements gradually rise to their sorted position like air bubbles floating to the surface of a
            //glass of water.
            for (int i = 0; i < numbers.Length - 1; i++)
            {
                for(int j = 0; j < numbers.Length - 1 - i; j++)
                {
                    if(numbers[j] > numbers[j+1])
                    {
                        int temp=numbers[j];
                        numbers[j]=numbers[j+1];
                        numbers[j + 1] = temp;
                    }
                }
            }
            Console.WriteLine(string.Join(" ",numbers));
            //// Bubble Sort -> Time: O(n^2) avg/worst, O(n) best | Space: O(1)
            ///

            //==========================================================================================================

            int[] numbers2 = { 5, 3, 1, 2, 4 };

            // Selection Sort -> Time: O(n^2) | Space: O(1)
            for (int i = 0; i < numbers2.Length - 1; i++)
            {
                int minIndex = i;

                for (int j = i + 1; j < numbers2.Length; j++)
                {
                    if (numbers2[j] < numbers2[minIndex])
                    {
                        minIndex = j;
                    }
                }

                int temp = numbers2[i];
                numbers2[i] = numbers2[minIndex];
                numbers2[minIndex] = temp;
            }

            Console.WriteLine("Sorted: " + string.Join(" ", numbers2));
            // Output: 1 2 3 4 5

            //=============================================================================================================

            // LINQ equivalent:
            int[] sortedLINQ = numbers2.OrderBy(x => x).ToArray();

            Console.WriteLine("SortedLINQ: " + string.Join(" ", sortedLINQ));
        }
    }
}
