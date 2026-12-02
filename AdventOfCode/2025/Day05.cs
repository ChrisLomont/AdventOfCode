

using System.ComponentModel.Design;

namespace Lomont.AdventOfCode._2025
{
    internal class Day05 : AdventOfCode
    {
        /*
2025 Day 5 part 1: 694 in 6210.9 us
2025 Day 5 part 2: 352716206375547 in 6897.4 us
        */

        object Run2()
        {
            long answer = 0;
            bool readRanges = true;
            List<(long L, long R)> ranges = new();
            List<long> ids = new();
            foreach (var line in ReadLines())
            {
                if (line.Trim() == "")
                {
                    readRanges = false;
                    continue;
                }
                if (readRanges)
                {
                    var nums = line.Split('-').Select(n => long.Parse(n)).ToList();
                    ranges.Add((nums[0], nums[1]));
                }
                else
                {
                    ids.Add(long.Parse(line));
                }
            }

            while (true)
            {
                int n = ranges.Count;
                int mi = -1, mj = -1;
                for (int i = 0; mi == -1 && i < n; ++i)
                    for (int j = i + 1; mi == -1 && j < n; ++j)
                    {
                        if (overlaps(i, j))
                        {
                            mi = i;
                            mj = j;
                        }
                    }
                if (mi == -1) break;
                var ri = ranges[mi];
                var rj = ranges[mj];
                ranges.RemoveAt(mj);
                ranges.RemoveAt(mi);
                var L = Math.Min(ri.L, rj.L);
                var R = Math.Max(ri.R, rj.R);
                ranges.Add((L,R));
            }

            foreach (var r in ranges)
                answer += r.R - r.L + 1;

            return answer;

            bool overlaps(int i, int j)
            {
                // detect range overlap
                var r1 = ranges[i];
                var r2 = ranges[j];

                // the two compare check (see https://nedbatchelder.com/blog/201310/range_overlap_in_two_compares.html)
                return r1.R >= r2.L && r2.R >= r1.L;               

            }

        }

        object Run1()
        {
            long answer = 0;
            bool readRanges = true;
            List<(long, long)> ranges = new();
            List<long> ids = new();
            foreach (var line in ReadLines())
            {
                if (line.Trim() == "")
                {
                    readRanges = false;
                    continue;
                }
                if (readRanges)
                {
                    var nums = line.Split('-').Select(n => long.Parse(n)).ToList();
                    ranges.Add((nums[0], nums[1]));
                }
                else {
                    ids.Add(long.Parse(line));
                }                
            }
            foreach (var id in ids)
            {
                if (InRange(id))
                    answer++;
            }

            return answer;
            bool InRange(long id)
            {
                foreach (var r in ranges)
                {
                    if (r.Item1 <= id && id <= r.Item2)
                        return true;

                }
                return false;

            }
        }

        public override object Run(bool part2)
        {
            return part2 ? Run2() : Run1();
        }
    }
}