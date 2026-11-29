namespace Duplicates_In_String
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name = "saikrishna";
            string text = name.ToLower();

            //by using hashset
            HashSet<char> uniqueChars = new HashSet<char>();
            HashSet<char> duplicateChars = new HashSet<char>();

            foreach (char c in text)
            {
                if (uniqueChars.Contains(c))
                {
                    duplicateChars.Add(c);
                }
                else
                {
                    uniqueChars.Add(c);
                }
            }

            //to print duplicates
            foreach (char c in duplicateChars)
            {
                Console.Write(c);
            }

            //Time : O(n) | Space : O(n)

            //===================================================================


            //===================================================================

            //by using LINQ
            List<char> duplicateCharsLINQ = text.GroupBy(c => c)
                                            .Where(g => g.Count() > 1)
                                            .Select(g => g.Key)
                                            .ToList();
            //         Input: "saikrishna"
            //           │
            //           ▼  .GroupBy(c => c)           ──► Put identical characters into buckets
            //               Buckets:
            //               's' : ['s', 's']
            //               'a' : ['a', 'a']
            //               'i' : ['i', 'i']
            //               'k' : ['k']
            //               'r' : ['r']
            //               'h' : ['h']
            //               'n' : ['n']
            //           │
            //           ▼  .Where(g => g.Count() > 1) ──► Keep ONLY buckets with more than 1 item
            //                Buckets left:
            //                's' : ['s', 's']  (Count = 2)
            //                'a' : ['a', 'a']  (Count = 2)
            //                'i' : ['i', 'i']  (Count = 2)
            //           │
            //           ▼  .Select(g => g.Key)        ──► Pick just the bucket label (the char)
            //               Output: 's', 'a', 'i'
            //           │
            //           ▼  .ToList()                  ──► Execute the query and pack into a List<char>
            //               Result: ['s', 'a', 'i']Input: "saikrishna"
            //           │
            //           ▼  .GroupBy(c => c)           ──► Put identical characters into buckets
            //               Buckets:
            //               's' : ['s', 's']
            //               'a' : ['a', 'a']
            //               'i' : ['i', 'i']
            //               'k' : ['k']
            //               'r' : ['r']
            //               'h' : ['h']
            //               'n' : ['n']
            //           │
            //           ▼  .Where(g => g.Count() > 1) ──► Keep ONLY buckets with more than 1 item
            //               Buckets left:
            //               's' : ['s', 's']  (Count = 2)
            //               'a' : ['a', 'a']  (Count = 2)
            //               'i' : ['i', 'i']  (Count = 2)
            //           │
            //           ▼  .Select(g => g.Key)        ──► Pick just the bucket label (the char)
            //               Output: 's', 'a', 'i'
            //           │
            //           ▼  .ToList()                  ──► Execute the query and pack into a List<char>
            //          List<char>
            //           Result: ['i', 's', 'a']

            //to print duplicates
            foreach (char c in duplicateCharsLINQ)
            {
                Console.Write(c);
            }
            // Output: isa
        }
    }
}
