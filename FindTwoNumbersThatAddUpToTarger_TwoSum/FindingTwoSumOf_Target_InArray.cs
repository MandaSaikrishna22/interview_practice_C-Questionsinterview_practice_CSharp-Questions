using System.Reflection.Emit;

namespace FindingTwoSumOf_Target_InArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 3, 2, 4 };
            int target = 7;

            // 1. Initialize to an empty array so it is always assigned before checking .Length
            int[] bruteForceResult = new int[0];

            // Time Complexity: O(n^2) | Space Complexity: O(1)
            if (nums != null && nums.Length >= 2)
            {
                for (int i = 0; i < nums.Length - 1; i++)
                {
                    for (int j = 1 + i; j < nums.Length; j++)
                    {
                        if (nums[i] + nums[j] == target)
                        {
                            // 2. Store the indices instead of using 'return' inside void Main()
                            bruteForceResult = new int[] { i, j };
                            break; // Exits the inner (j) loop
                        }
                    }

                    // 3. Exit the outer (i) loop too once the matching pair is found
                    if (bruteForceResult.Length == 2)
                    {
                        break;
                    }
                }
            }

            if (bruteForceResult.Length == 2)
            {
                int firstIndex = bruteForceResult[0];
                int secondIndex = bruteForceResult[1];

                Console.WriteLine($"Brute Force: Indices [{firstIndex}, {secondIndex}] -> {nums[firstIndex]} + {nums[secondIndex]} = {target}");
                // Output: Brute Force: Indices [0, 2] -> 3 + 4 = 7
            }
            else
            {
                Console.WriteLine("Brute Force: No pair found.");
            }
            // Time Complexity: O(n^2) | Space Complexity: O(1)

            //===================================================================================================================================

            // 2. HASHMAP (DICTIONARY) APPROACH
            int[] hashMapResult = new int[0];

            if (nums != null && nums.Length >= 2)
            {
                // Key = number from array, Value = its index in the array
                Dictionary<int, int> seen = new Dictionary<int, int>();

                for (int i = 0; i < nums.Length; i++)
                {
                    int needed = target - nums[i];

                    // Step 1: Check if the matching partner was already visited
                    if (seen.ContainsKey(needed))
                    {
                        hashMapResult = new int[] { seen[needed], i };
                        break; // Exits the loop once the pair is found
                    }

                    // Step 2: Store current number and its index for future lookups
                    if (!seen.ContainsKey(nums[i]))
                    {
                        seen[nums[i]] = i;
                    }
                }
            }

            if (hashMapResult.Length == 2)
            {
                int firstIndex = hashMapResult[0];
                int secondIndex = hashMapResult[1];

                Console.WriteLine($"HashMap: Indices [{firstIndex}, {secondIndex}] -> {nums[firstIndex]} + {nums[secondIndex]} = {target}");
                // Output: HashMap: Indices [0, 2] -> 3 + 4 = 7
            }
            else
            {
                Console.WriteLine("HashMap: No pair found.");
            }

            // Time Complexity:  O(n) -> Single pass through the array
            // Space Complexity: O(n) -> Dictionary stores up to n visited numbers

            //=======================================================================================================================


            int[] result = new int[0];


            int[] values= new int[nums.Length];
            int[] indices = new int[nums.Length];


            for(int i=0; i<nums.Length; i++ )
            {
                values[i] = nums[i];
                indices[i] = i;
            }

            // To check before array sort
            Console.WriteLine("Before Sort - Values  : " + string.Join(",", values));  // 3,2,4
            Console.WriteLine("Before Sort - Indices : " + string.Join(",", indices)); // 0,1,2

            // Sort 'values' in ascending order; 'indices' moves along with it
            Array.Sort(values, indices);

            // To check after array sort
            Console.WriteLine("After Sort  - Values  : " + string.Join(",", values));  // 2,3,4
            Console.WriteLine("After Sort  - Indices : " + string.Join(",", indices)); // 1,0,2

            int left = 0;
            int right = nums.Length - 1;

            while (left < right)
            {
                // Use 'values' (sorted), NOT 'nums' (unsorted)
                int sum = values[left] + values[right];

                if (sum == target)
                {
                    result = new int[] { indices[left], indices[right] };
                    break; // Exits the while loop once the pair is found
                }
                else if (sum < target)
                {
                    left++; // Sum is too small -> move left pointer right
                }
                else
                {
                    right--; // Sum is too large -> move right pointer left
                }
            }

            if (result.Length == 2)
            {
                Console.WriteLine($"Two Pointers: Indices [{result[0]}, {result[1]}] -> {nums[result[0]]} + {nums[result[1]]} = {target}");
                // Output: Two Pointers: Indices [0, 2] -> 3 + 4 = 7
            }
            else
            {
                Console.WriteLine("Two Pointers: No pair found.");
            }

            // Time Complexity:  O(n log n) due to sorting (O(n) if already sorted)
            // Space Complexity: O(n) for the two helper arrays


            Console.ReadLine();
        }


    }
}
