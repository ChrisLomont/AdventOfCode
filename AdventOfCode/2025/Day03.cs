

namespace Lomont.AdventOfCode._2025
{
    internal class Day03 : AdventOfCode
    {
        /*
   2025 Day 3 part 1: 17321 in 34122.1 us
   2025 Day 3 part 2: 171989894144198 in 112118.7 us
        */

        object Run2()
        {
            long answer = 0, d = 12;
            foreach (var s in ReadLines())
            {
                // T[i,j] = best score using j digits from suffix s[i..]
                // 0 filled, which initializes
                var T = new long[s.Length + 1, d + 1];

                for (var j = 1; j <= d; ++j)
                    for (var i = s.Length - j; i >= 0; --i)
                        T[i, j] = Math.Max(
                            T[i + 1, j], // s[i] not in answer
                            (s[i] - '0') * (long)Math.Pow(10, j - 1) + T[i + 1, j - 1] // s[i] in answer
                            );

                answer += T[0, d];
            }

            return answer;
        }

        object Run1()
        {
            long answer = 0;
            // var (w,h,g) = DigitGrid();
            // var (w,h,g) = CharGrid();
            // ProcessAllLines(new() { ... regex->action list ... });
            foreach (var line in ReadLines())
            {
                var max = 0;
                var len = line.Length;
                for (int i = 0; i < len; ++i)
                    for (int j = i+1; j < len; ++j)
                    {
                        var s = "" + line[i] + line[j];
                        var n = int.Parse(s);
                        if (n > max)
                            max = n;
                    }
                answer += max;
            }

            return answer;
        }

        public override object Run(bool part2)
        {
            return part2 ? Run2() : Run1();
        }
    }
}