

namespace Lomont.AdventOfCode._2025
{
    internal class Day02 : AdventOfCode
    {
        /*
   2025 Day 2 part 1: 16793817782 in 150676.5 us
   2025 Day 2 part 2: 27469417404 in 246092.6 us
        */

        object Run2()
        {
            long answer = 0;
            // var (w,h,g) = DigitGrid();
            // var (w,h,g) = CharGrid();
            // ProcessAllLines(new() { ... regex->action list ... });
            foreach (var line in ReadLines())
            {
                var ranges = line.Split(',');
                foreach (var r in ranges)
                {
                    var ns = r.Split('-').ToList();
                    var left = long.Parse(ns[0]);
                    var right = long.Parse(ns[1]);
                    for (long n = left; n <= right; n++)
                    {
                        var s = $"{n}";
                        if (Invalid(s))
                        {
                            answer += n;
                        }
                    }

                }
            }

            return answer;
            bool Invalid(string s)
            {
                var len = s.Length;
                for (int pieceLen = 1; pieceLen <= len/2; ++pieceLen)
                {
                    if ((len%pieceLen)==0)
                    { // divides
                        var numPieces = len/pieceLen;
                        var matches = true;
                        var m = s[0..pieceLen];
                        for (int piece = 1; matches && piece < numPieces; ++piece) {
                            matches &= m == s[(pieceLen*piece)..(pieceLen*(piece+1))];
                        }
                        if (matches)
                            return true;
                    }

                }
                return false;
            }
        }

        object Run1()
        {
            long answer = 0;
            // var (w,h,g) = DigitGrid();
            // var (w,h,g) = CharGrid();
            // ProcessAllLines(new() { ... regex->action list ... });
            foreach (var line in ReadLines())
            {
                var ranges = line.Split(',');
                foreach (var r in ranges)
                {
                    var ns = r.Split('-').ToList();
                    var left = long.Parse(ns[0]);
                    var right = long.Parse(ns[1]);
                    for (long n = left; n <= right; n++)
                    {
                        var s = $"{n}";
                            if (Invalid(s))
                            {
                                answer += n;
                            }
                     }
                    
                }
            }

            return answer;
            bool Invalid(string s)
            {
                var len = s.Length;
                if ((len & 1) == 1) return false;
                var left  = s[0..(len / 2)];
                var right = s[(len/2)..];
                Trace.Assert(left.Length == right.Length);
                return left == right;
            }
        }

        public override object Run(bool part2)
        {
            return part2 ? Run2() : Run1();
        }
    }
}