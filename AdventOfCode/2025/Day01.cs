

namespace Lomont.AdventOfCode._2025
{
    internal class Day01 : AdventOfCode
    {
        /*
   2025 Day 1 part 1: 1034 in 1773.3 us
   2025 Day 1 part 2: 6166 in 6393.8 us

        */
        object Run2()
        {
            long answer = 0;
            // var (w,h,g) = DigitGrid();
            // var (w,h,g) = CharGrid();
            // ProcessAllLines(new() { ... regex->action list ... });
            int pos = 50;
            foreach (var line in ReadLines())
            {
                var sign = line[0];
                var n = int.Parse(line[1..]);
                int delta = 1;
                if (sign == 'L')
                    delta = -1;
                for (int i = 0; i < n; ++i)
                    Update(delta);
            }

            return answer;
            void Update(int step)
            {
                pos = (pos + step + 100) % 100;
                if (pos == 0)
                    answer++;
            }
        }

        object Run1()
        {
            long answer = 0;
            // var (w,h,g) = DigitGrid();
            // var (w,h,g) = CharGrid();
            // ProcessAllLines(new() { ... regex->action list ... });
            int pos = 50;
            foreach (var line in ReadLines())
            {
                var sign = line[0];
                var n = int.Parse(line[1..])%100;
                if (sign == 'L')
                    n = 100 - n;
                pos = (pos + n + 100) % 100;
                if (pos == 0)
                    answer++;
            }

            return answer;
        }

        public override object Run(bool part2)
        {
            return part2 ? Run2() : Run1();
        }
    }
}