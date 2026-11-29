namespace Merging_of_TwoArrays_and_SortThem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] firstArr = { 1, 5, 3 };
            int[] secondArr = { 7, 6, 4,2 };
            int[] mergedArr = new int[firstArr.Length + secondArr.Length];

            //insert firstArray in mergedArray
            for (int i = 0; i < firstArr.Length; i++)
            {
                mergedArr[i] = firstArr[i];
            }
            //insert secondArray in mergedArray
            for (int j = 0; j < secondArr.Length; j++)
            {
                mergedArr[firstArr.Length+j]= secondArr[j];
            }
            //Sort the mergedArray by using bubble sort
            for(int i = 0; i < mergedArr.Length-1; i++)
            {
                for(int j = 0; j<mergedArr.Length-1-i; j++)
                {
                    if(mergedArr[j] > mergedArr[j + 1])
                    {
                        int temp = mergedArr[j];
                        mergedArr[j]=mergedArr[j + 1];
                        mergedArr[j+1]= temp;
                    }
                }
            }
            string result = "[" + string.Join(", ", mergedArr) + "]";
            Console.WriteLine(result);
            Console.ReadKey();
          
          //output: [1, 2, 3, 4, 5, 6, 7]
        }
    }
}
