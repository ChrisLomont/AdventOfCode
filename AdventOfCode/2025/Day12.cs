

namespace Lomont.AdventOfCode._2025
{
    internal class Day12 : AdventOfCode
    {
        object Run2()
        {
            long answer = 0;

            foreach (var line in ReadLines())
            {
                var nums = Numbers64(line);
            }

            return answer;
        }

        class Shape
        {
            public int area = 0;
            public Shape(List<string> lines)
            {
                w = lines[0].Length;
                h = lines.Count;

                int[,] p = new int[w,h];
                shapes.Add(p);
                for (int i = 0; i < w; i++) {
                    for (int j = 0; j < h; j++)
                    {
                        var c= lines[j][i] == '#' ? 1 : 0; ;
                        p[i, j] = c;
                        area += c;
                    }
                }

                // add 1,2,3 as rotations
                Rot(0); Rot(1); Rot(2); 
                // a flip is #4
                Flip(0);
                Rot(4); Rot(5); Rot(6);
            }

            void Rot(int index)
            {
                // rotate 90
                var p = shapes[index];
                var q = new int[w, h];
                shapes.Add(q);
                for (int i = 0; i < w; i++)
                {
                    for (int j = 0; j < h; j++)
                    {
                        q[i, j] = p[h-j-1,i];
                    }
                }
            }
            void Flip(int index)
            {
                var p = shapes[index];
                var q = new int[w,h];
                shapes.Add(q);
                for (int i = 0; i < w; i++)
                {
                    for (int j = 0; j < h; j++)
                    {
                        q[i, j] = p[w-i-1,j];
                    }
                }
            }

            public int w, h;
            // 8 orientations
            public List<int[,]> shapes = new List<int[,]>();
            
        }

        List<Shape> shapes = new();

        object Run1()
        {
            long answer = 0;
            // var (w,h,g) = DigitGrid();
            // var (w,h,g) = CharGrid();
            // ProcessAllLines(new() { ... regex->action list ... });
            List<string> shapedef = new();
            shapes = new();
            foreach (var line in ReadLines())
            {
                if (line.Contains('#') || line.Contains('.'))
                {
                    shapedef.Add(line);                    
                }
                else if (line.Contains('x'))
                {
                    // 4x4: 0 0 0 0 2 0
                    var n = Numbers(line);
                    var w = n[0];
                    int h = n[1];
                    long area = 0;
                    for (int j = 2; j < n.Count; j++)
                    {
                        area += n[j] * shapes[j-2].area;
                    }
                    // works :/
                    answer += area < w * h ? 1:0;
                    double ratio = area;
                    ratio /= w*h;
                    //Console.WriteLine(ratio);

                    //answer += IsSolvable(line);

                }
                else if (line.EndsWith(':'))
                {

                }
                else if (line.Trim() == "")
                {
                    if (shapedef.Count > 0) {
                        AddShape(shapedef);
                        shapedef.Clear();
                    }

                }
                else
                {
                    throw new Exception("Unknown line");

                }
            }

            return answer;
        }

        void AddShape(List<string> lines)
        {
            shapes.Add(new Shape(lines));
        }

        int IsSolvable(string line)
        {
            return 0;

        }

        public override object Run(bool part2)
        {
            return part2 ? Run2() : Run1();
        }
    }
}