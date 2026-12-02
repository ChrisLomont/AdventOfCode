

namespace Lomont.AdventOfCode._2025
{
    internal class Day07 : AdventOfCode
    {
        object Run2()
        {
            var (w, h, g) = CharGrid();

            vec2 s = new();
            Apply(g, (i, j, c) =>
            {
                if (c == 'S')
                {
                    s = new vec2(i,j);
                }
                return c;
            });
            Dictionary<string, long> counts = new();

            return CountTimelines(s);


            long CountTimelines(vec2 s)
            {
                string key = $"{s.x}_{s.y}";
                if (counts.ContainsKey(key))
                    return counts[key];

                long count = 1;
                var (i, j) = s;
                while (j<h)
                {
                    if (g[i,j] == '^')
                    {
                        count = CountTimelines(new vec2(i-1,j)) + CountTimelines(new vec2(i+1,j));
                        break;
                    }
                    ++j;
                }

                counts.Add(key, count);
                return count;
            }
        }

        object Run1()
        {
            var (w,h,g) = CharGrid();

            Queue<(int, int)> beams = new();
            Apply(g,(i, j, c) =>
            {
                if (c == 'S')
                {
                    beams.Enqueue((i, j));
                }
                return c;
            });

            HashSet<string> hit = new();

            while (beams.Count > 0) { 
                var (i,j) = beams.Dequeue();
                while (j<h)
                {
                    if (g[i,j] == '^')
                    {
                        AddHit(i, j);
                        break;
                    }
                    j++;
                }
            }
            return hit.Count;

            void AddHit(int i, int j)
            {
                string key = $"{i}_{j}";
                if (!hit.Contains(key))
                {
                    hit.Add(key);
                    beams.Enqueue((i - 1, j));
                    beams.Enqueue((i + 1, j));
                }
            }
        }

        public override object Run(bool part2)
        {
            return part2 ? Run2() : Run1();
        }
    }
}