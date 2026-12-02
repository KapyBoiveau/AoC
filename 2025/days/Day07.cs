
namespace _2025.Days
{
    public partial class Day07
    {
        public static void Solution()
        {
            List<string> lines = [.. File.ReadAllLines("input.txt").Where((_, i) => i%2 == 0)];
            List<int> beamsPos = [lines[0].IndexOf('S')];
            foreach (string line in lines[1..])
            {
                var targets = AllIndexesOf(line, '^').ToHashSet();
                var splits = beamsPos.Where(targets.Contains); // Intersect(AllIndexesOf(line, '^'))
                beamsPos = [.. beamsPos.Where(pos => !targets.Contains(pos))]; // .ExceptWith(splits)
                beamsPos.AddRange(splits.SelectMany(s => new []{s-1, s+1})); // .UnionWith()
            } // trop lent / trop d'opérations
            // plus propre d'avoir un combot (index, nb beams) plutôt que masse doublons
            
            Console.WriteLine($"Total : {beamsPos.Count}");
        }

        public static IEnumerable<int> AllIndexesOf(string line, char c)
        {
            int minIndex = line.IndexOf(c);
            while (minIndex != -1)
            {
                yield return minIndex;
                minIndex = line.IndexOf(c, minIndex + 1);
            }
        }
    }
}