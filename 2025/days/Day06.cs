
namespace _2025.Days
{
    public partial class Day06
    {
        public static void Solution(int part)
        {
            var lines = File.ReadAllLines("input.txt");
 
            var operators = lines[^1]
                .Split(' ',StringSplitOptions.RemoveEmptyEntries);

            var numbers = GetNumbers(lines[..^1], operators.Length, part);

            long total = operators
                .Select((op, i) => numbers[i]
                    .Aggregate((a, b) => op == "+" ? a + b : a * b))
                .Sum();
            
            Console.WriteLine($"Total : {total}");
        }

        private static List<List<long>> GetNumbers(string[] lines, int length, int part)
        {
            if (part == 1)
            {
                var numbers = lines
                    .Select(line => line
                        .Split(' ',StringSplitOptions.RemoveEmptyEntries)
                        .Select(long.Parse)
                        .ToList());

                return [.. Enumerable.Range(0, length)
                    .Select(i => numbers
                        .Select(row => row[i])
                        .ToList())];
            } 
            else
            {
                char[][] linesChar = [.. lines.Select(line => line.ToCharArray())];

                IEnumerable<long> vertical = Enumerable.Range(0, length)
                    .Select(i => string.Concat(linesChar.Select(row => row[i])))
                    .Select(s => string.IsNullOrWhiteSpace(s) ? 0 : long.Parse(s));

                return vertical.Aggregate(new List<List<long>>{new()}, (list, nb) => 
                    {
                        if (nb == 0) list.Add([]);
                        else list[^1].Add(nb);
                        return list;
                    });
            }
        }
    }
}