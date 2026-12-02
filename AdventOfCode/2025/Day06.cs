

namespace Lomont.AdventOfCode._2025
{
    internal class Day06 : AdventOfCode
    {
        object Run2()
        {
            long answer = 0;
            var (w,h,g) = CharGrid();

            char op = ' ';
            long total = 0;
            for (int i = 0; i < w; ++i)
            {
                string col = "";
                for (int j = 0; j < h; ++j)
                {
                    col += g[i, j];
                }
                col = col.Trim();
                if (col.Length == 0)
                {
                    //Console.WriteLine($" = {total}");
                    answer += total;
                    total = 0;

                }
                else if (!Char.IsDigit(col[^1]))
                {
                    op = col[^1];
                    col = col[0..^1].Trim();
                    total = long.Parse(col);
                    //Console.Write($"{total}");
                }
                else 
                {
                    checked
                    {
                        var n = long.Parse(col);
                        total = op == '+' ? total + n : total * n;
                        //Console.Write($" {op} {n}");
                    }
                }
            }
            answer += total; // final add?
            return answer; 

        }

        object Run1()
        {
            long answer = 0;
            // var (w,h,g) = DigitGrid();
            // var (w,h,g) = CharGrid();
            // ProcessAllLines(new() { ... regex->action list ... });
            List<List<long>> cols = new();
            foreach (var line in ReadLines())
            {
                if (Char.IsDigit(line.Trim()[0]))
                    {
                    var nums = Numbers64(line);
                    if (cols.Count == 0)
                    {
                        foreach (var n in nums)
                        {
                            List<long> c = new List<long>();
                            c.Add(n);
                            cols.Add(c);
                        }
                    }
                    else
                    {
                        for (int i = 0; i < nums.Count; ++i)
                        {
                            cols[i].Add(nums[i]);
                        }
                    }
                }
                else {
                    var ops = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    for (int i = 0; i < ops.Length; ++i)
                    {
                        var col = cols[i];
                        var op = ops[i];
                        long total = col[0];
                        for (int j = 1; j < col.Count; ++j)
                        {
                            checked
                            {
                                if (op == "+")
                                    total += col[j];
                                else if (op == "*")
                                    total *= col[j];
                                else 
                                    throw new Exception("Unknown op " + op);
                            }
                        }
                        answer += total;
                    }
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