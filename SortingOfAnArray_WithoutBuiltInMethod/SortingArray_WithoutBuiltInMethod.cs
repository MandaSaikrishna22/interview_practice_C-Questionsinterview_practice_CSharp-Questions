namespace SortingArray_WithoutBuiltInMethod
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 5, 3, 1, 2, 4 };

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

        }
    }
}
