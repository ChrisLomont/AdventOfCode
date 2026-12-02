

namespace Lomont.AdventOfCode._2025
{
    internal class Day11 : AdventOfCode
    {
        /*
         2025 Day 11 part 1: 643 in 4919.3 us
         2025 Day 11 part 2: 417190406827152 in 6713.4 us
         */
        class Node
        {
            public string name = "";
            public List<string> outputs = new();
        }
        List<Node> nodes = new();

        long Rec(string src, string target, Dictionary<string,long> hist)
        {
            if (src == target) return 1;
            if (hist.ContainsKey(src))
                return hist[src];
            var n = nodes.Find(n => n.name == src);
            long c = n != null ? n.outputs.Sum(n => Rec(n, target, hist)) : 0;
            hist.Add(src,c);
            return c;
        }

        // 417190406827152
        object Run2()
        {
            nodes = new();
            foreach (var line in ReadLines())
            {
                var w = line.Split(' ');
                nodes.Add(
                    new Node
                    {
                        name = w[0][0..^1],
                        outputs = w[1..].ToList()
                    }
                    );
            }

            var a1 = Rec("svr", "fft", new());
            var a2 = Rec("fft", "dac", new());
            var a3 = Rec("dac", "out", new());

            var a4 = Rec("svr", "dac",  new());
            var a5 = Rec("dac", "fft", new());
            var a6 = Rec("fft", "out", new());

            return a1 * a2 * a3 + a4 * a5 * a6;
        }


        object Run1()
        {
            nodes = new();
            foreach (var line in ReadLines())
            {
                var w = line.Split(' ');
                nodes.Add(
                    new Node
                    {
                        name = w[0][0..^1],
                        outputs = w[1..].ToList()
                    }
                    );
            }

            return Rec("you","out",new());
        }

        public override object Run(bool part2)
        {
            return part2 ? Run2() : Run1();
        }
    }
}