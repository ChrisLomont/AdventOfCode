

namespace Lomont.AdventOfCode._2025
{
    internal class Day04 : AdventOfCode
    {
        /*
   2025 Day 4 part 1: 1346 in 3239.5 us
   2025 Day 4 part 2: 8493 in 21791.5 us
        */

        object Run2()
        {
            long answer = 0;
            // var (w,h,g) = DigitGrid();
            var (w, h, g) = CharGrid();

            while (true)
            {
                var cur = answer;

                Apply(g, (i, j, c) => {
                    if (c != '@')
                        return g[i, j];

                    int ct = 0;
                    for (int ii = -1; ii <= 1; ++ii)
                        for (int jj = -1; jj <= 1; ++jj)
                        {
                            if (ii == 0 && jj == 0) continue;
                            int i2 = i + ii, j2 = j + jj;
                            if (0 <= i2 && 0 <= j2 && i2 < w && j2 < h)
                            {
                                if (g[i2, j2] == '@')
                                    ct++;
                            }

                        }
                    if (ct < 4)
                    {
                        answer++;
                        return '.';
                    }
                    return g[i, j];
                });
                if (cur == answer) break;
            }
            return answer;
        }

        object Run1()
        {
            long answer = 0;
            // var (w,h,g) = DigitGrid();
            var (w,h,g) = CharGrid();
            Apply(g, (i,j,c) => {
                if (c != '@')
                    return g[i, j];

                int ct = 0;
                for (int ii = -1; ii <= 1; ++ii)
                    for (int jj = -1; jj <= 1; ++jj)
                    {
                        if (ii == 0 && jj == 0) continue;
                        int i2 = i + ii, j2 = j + jj;
                        if (0<=i2 && 0 <= j2 && i2<w&&j2<h)
                        {
                            if (g[i2, j2] == '@')
                                ct++;
                        }

                    }
                if (ct < 4)
                    answer++;
                return g[i, j];
            });

     

            return answer;
        }

        public override object Run(bool part2)
        {
            return part2 ? Run2() : Run1();
        }
    }
}