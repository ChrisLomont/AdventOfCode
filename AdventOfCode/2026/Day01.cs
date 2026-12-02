

namespace Lomont.AdventOfCode._2026
{
    internal class Day01 : AdventOfCode
    {
        object Run2()
        {
            Dictionary<long, int> counts = new();
            foreach (var line in ReadLines())
            {
                long key = long.Parse(line);
                if (!counts.ContainsKey(key))
                    counts.Add(key, 0);
                counts[key]++;
            }

            var lst = counts.OrderBy(kv => kv.Value).ToList();

            long answer = lst[0].Key * lst[1].Key * lst[2].Key;

            return answer;
        }

        object Run1()
        {
            Dictionary<long, int> counts = new();
            foreach (var line in ReadLines())
            {
                long key = long.Parse(line);
                if (!counts.ContainsKey(key))
                    counts.Add(key, 0);
                counts[key]++;
            }

            var lst = counts.OrderByDescending(kv => kv.Value).ToList();

            long answer = lst[0].Key * lst[1].Key * lst[2].Key;

            return answer;
        }

        public override object Run(bool part2)
        {
            return part2 ? Run2() : Run1();
        }
    }
}