using System.Net.Sockets;
using static System.Net.Mime.MediaTypeNames;

namespace FrequencyOfEachCharacter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string str = "banana";
            // Output:
            // b: 1
            // a: 3
            // n: 2

            var frequencyMap = new Dictionary<char, int>();

            foreach(char c in str)
            {
                if(frequencyMap.ContainsKey(c))
                {
                    frequencyMap[c] = frequencyMap[c] + 1;

                }
                else
                {
                    frequencyMap[c]  = 1;
                }
            }

            foreach(var entity in frequencyMap)
            {
                Console.WriteLine(entity.Key +" : "+entity.Value);
            }
            //1. Traditional Approach (Dictionary<char, int> — Standard Optimal) --> Time: O(n) | Space: O(k) where $k$ is the number of unique characters

            //==================================================================================================================


            Dictionary<char, int> frequencyLINQ = str
                .GroupBy(c => c)
                .ToDictionary(group => group.Key, group => group.Count());

       //     Input: "banana"  ──►  'b', 'a', 'n', 'a', 'n', 'a'
       //       │
       //       ▼  .GroupBy(c => c)   (Creates 3 buckets)
       //       ├── Bucket 1: Key = 'b'  ──►  [ 'b' ]
       //       ├── Bucket 2: Key = 'a'  ──►  [ 'a', 'a', 'a' ]
       //       └── Bucket 3: Key = 'n'  ──►  [ 'n', 'n' ]
       //       │
       //       ▼  .ToDictionary(group => group.Key, group => group.Count())
       //       ├── 'b' : 1
       //       ├── 'a' : 3
       //       └── 'n' : 2Input: "banana"  ──►  'b', 'a', 'n', 'a', 'n', 'a'
       //       │
       //       ▼  .GroupBy(c => c)   (Creates 3 buckets)
       //       ├── Bucket 1: Key = 'b'  ──►  [ 'b' ]
       //       ├── Bucket 2: Key = 'a'  ──►  [ 'a', 'a', 'a' ]
       //       └── Bucket 3: Key = 'n'  ──►  [ 'n', 'n' ]
       //       │
       //       ▼  .ToDictionary(group => group.Key, group => group.Count())
       //       ├── 'b' : 1
       //       ├── 'a' : 3
       //       └── 'n' : 2

            foreach (var entryLINQ in frequencyLINQ)
            {
                Console.WriteLine($"{entryLINQ.Key}: {entryLINQ.Value}");
            }

            //2. LINQ Approach (GroupBy + ToDictionary) --> Time: O(n) | Space: O(n) (allocates internal grouping buffers)

            //==================================================================================================================


            int[] counts = new int[256];

            foreach (char c in str)
            {
                counts[c]++;
            }

            for (int i = 0; i < counts.Length; i++)
            {
                if (counts[i] > 0)
                {
                    char letter = (char)i;   // Turn slot number (e.g., 97) back into a letter ('a')
                    int count = counts[i];   // Get how many times that letter appeared (e.g., 3)

                    Console.WriteLine(letter + ": " + count);
                }
            }

            //3. High-Performance ASCII Optimization (int[256]) --> Time: O(n) | Space: O(1) (fixed 256-element array)
            Console.ReadLine();

        }
    }
}
