

using System.Runtime.InteropServices;

namespace Lomont.AdventOfCode._2026
{
    internal class Day02 : AdventOfCode
    {
        int dist(char c, char cur)
        {
            // roygbv
            string mv = "roygbvroygbv";
            var i1 = mv.IndexOf(c); // 0-5
            var i2 = mv.IndexOf(cur); // 0-5
            var d = i1 - i2;
            if (d <= 0) d += 6;
            return d;
        }

        object Run2()
        {
            long answer = 0;
            int [] counts = new int[6];
            // roygbv
            string mv = "roygbvroygbv";
            foreach (var line in ReadLines())
            {
                int curpos = 0; // index into counts
                foreach (var c in line)
                {
                    if (c == 'r') counts[0]++;
                    else if (c == 'o') counts[1]++;
                    else if (c == 'y') counts[2]++;
                    else if (c == 'g') counts[3]++;
                    else if (c == 'b') counts[4]++;
                    else if (c == 'v') counts[5]++;
                    else throw new Exception("bad char");
                }
                while (true)
                {
                    int best = curpos; // best move, each a 6
                    int score = 6;
                    while (counts[best] == 0 && score > 0)
                    {
                        best = (best - 1 + 6) % 6;// try one less...
                        score -= 1;
                    }
                    if (score == 0) break;

                    // go to spot:
                    answer += score;
                    // now can move 6 per...
                    answer += 6 * (counts[best]-1);
                    counts[best] = 0; // used up
                    curpos = best;
                }

            }
            return answer;
        }

        object Run1()
        {
            long answer = 0;
            // roygbv
            string mv = "roygbvroygbv";
            foreach (var line in ReadLines())
            {
                char cur = 'r';
                foreach (var c in line)
                {
                    var i1 = mv.IndexOf(c); // 0-5
                    var i2 = mv.IndexOf(cur); // 0-5
                    var d = i1 - i2;
                    if (d <= 0) d += 6;
                    answer += d;
                    cur = c;
                }
            }

            return answer;
        }

        public override object Run(bool part2)
        {
            return part2 ? Run2() : Run1();
        }
    }
}