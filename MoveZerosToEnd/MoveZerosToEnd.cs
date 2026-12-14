namespace MoveZerosToEnd
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            // 1. Optimal Approach A: Two-Pointer Overwrite + Fill Zeros (In-Place)
            int[] nums1 = { 0, 1, 0, 3, 12 };
            MoveZeros_OverwriteAndFill(nums1);
            Console.WriteLine("Two-Pointer (Overwrite + Fill): " + string.Join(", ", nums1));// Output: 1, 3, 12, 0, 0

            // Time: O(n) | Space: O(1)

            //=========================================================================================================================

            // 2. Optimal Approach B: Single-Pass Two-Pointer Swap (In-Place)
            
            int[] nums2 = { 0, 1, 0, 3, 12 };
            MoveZeros_SinglePassSwap(nums2);
            Console.WriteLine("Two-Pointer (Single-Pass Swap): " + string.Join(", ", nums2)); // Output: 1, 3, 12, 0, 0

            // Time: O(n) | Space: O(1)
            // ========================================================================================================================


            // 3. LINQ Approach (Creates a New Array)
            
            int[] nums3 = { 0, 1, 0, 3, 12 };
            int[] linqResult = nums3
                .Where(x => x != 0)
                .Concat(nums3.Where(x => x == 0))
                .ToArray();

            Console.WriteLine("LINQ Result : " + string.Join(", ", linqResult));
            // Output: 1, 3, 12, 0, 0

            // Time: O(n) | Space: O(n)
            // ========================================================================================================================

            Console.ReadLine();
        }
        // Approach A: Shift all non-zero elements to the front, then fill the rest with 0
        private static void MoveZeros_OverwriteAndFill(int[] nums)
        {
            if (nums == null || nums.Length <= 1)
            {
                return;
            }

            int writeIndex = 0;

            // Step 1: Copy every non-zero element forward in its original order
            for (int readIndex = 0; readIndex < nums.Length; readIndex++)
            {
                if (nums[readIndex] != 0)
                {
                    nums[writeIndex] = nums[readIndex];
                    writeIndex++;
                }
            }

            while(writeIndex < nums.Length)
            {
                nums[writeIndex] = 0;
                writeIndex++;
            }

        }
        private static void MoveZeros_SinglePassSwap(int[] nums2)
        {
            if (nums2 == null || nums2.Length <= 1)
            {
                return;
            }

            int writeIndex = 0;

            for(int readIndex=0; readIndex < nums2.Length; readIndex++)
            {
                if(nums2[readIndex] != 0)
                {
                    int temp=nums2[writeIndex];
                    nums2[writeIndex] = nums2[readIndex];
                    nums2[readIndex] = temp;
                    writeIndex++;
;
                }
            }
        }

    }
}
