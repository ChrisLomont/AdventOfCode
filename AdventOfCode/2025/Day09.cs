

using System.ComponentModel;
using System.Security.Cryptography;

namespace Lomont.AdventOfCode._2025
{
    internal class Day09 : AdventOfCode
    {

        long Brute(List<vec2> pts)
        {
            long bestSoFar = 0;
            List<(vec2, vec2)> rects = new();
            var n = pts.Count;
            for (int i = 0; i < n; ++i)
                for (int j = i + 1; j < n; ++j)
                {
                    var p1 = pts[i];
                    var p2 = pts[j];
                    var area = Area(p1, p2);
                    if (area < bestSoFar)
                        continue;
                    if (!Intersects(p1, p2))
                    {
                        bestSoFar = Math.Max(bestSoFar, area);
                        rects.Add((p1, p2));
                    }
                }
            Console.WriteLine($"Rects {rects.Count}");

            return rects.Max(r=>Area(r.Item1,r.Item2));



            bool Intersects(vec2 a, vec2 b)
            {
                var p1 = vec2.Min(a, b);
                var p2 = vec2.Max(a, b);

                for (int i = 0; i < n; ++i)
                {
                    var s1 = pts[i];
                    var s2 = pts[(i+1)%n];
                    var d = s2 - s1;
                    var isV = d.x == 0;
                    var isH = d.y == 0;

                    // enough to test one end, wraps
                    var xIn = p1.x < s1.x && s1.x < p2.x;
                    var yIn = p1.y < s1.y && s1.y < p2.y;

                    // pt inside
                    if (xIn && yIn)
                    {
                        return true;
                    }

                    if ( isV && xIn)
                    { // possible hit of vertical seg
                        var outb1 = p1.y < Math.Min(s1.y, s2.y);
                        var outb2 = p2.y > Math.Max(s1.y, s2.y);
                        if (!(outb1 || outb2))
                            return true;
                    }
                    if (isH && yIn)
                    { // possible hit of horiz seg
                        var outb1 = p1.x < Math.Min(s1.x, s2.x);
                        var outb2 = p2.x > Math.Max(s1.x, s2.x);
                        if (!(outb1 || outb2))
                            return true;
                    }
                }
                return false;
            }





        }

        long Area(vec2 a, vec2 b)
        {
            var (x,y) = a - b;
            long ar = Math.Abs(x) + 1;
            ar *= Math.Abs(y) + 1;
            return ar;
        }

        object Run2()
        {
            // plot points, is large circle with a notch in middle
            long answer = 0;
            // var (w,h,g) = DigitGrid();
            // var (w,h,g) = CharGrid();
            // ProcessAllLines(new() { ... regex->action list ... });
            List<vec2> pts = new();
            foreach (var line in ReadLines())
            {
                var nums = Numbers(line);
                vec2 v = new(nums[0], nums[1]);
                pts.Add(v);
            }
            int n = pts.Count;

            return Brute(pts); // 4 seconds, other 10 ms

            //foreach (var p in pts)
            //    Console.Write($"{{{p.x},{p.y}}},");
            //Console.WriteLine();

            //Console.WriteLine($"Pts {pts.Count}");
/*
            long distHV = 0;
            for (int i = 0; i < n; ++i)
                for (int j = i + 1; j <= n; ++j)
                {
                    var d = pts[i] - pts[j%n];
                    long dx = Math.Abs(d.x);
                    long dy = Math.Abs(d.y);
                    if (dx*dy ==0 && (j==i+1) && (distHV < dx || distHV < dy))
                    {
                        distHV = Math.Max(dx,dy);
                        Console.WriteLine($"{distHV} {i} {j} {pts[i]} {pts[j]}");
                    }
                    long area = Math.Abs(d.x) + 1;
                    area *= Math.Abs(d.y) + 1;
                    answer = Math.Max(answer, Math.Abs(area));
                }
*/

            // mine:
            //       i=247, j = 248 is length 92932
            // then  i=248, j = 249 is length 92932
            // 92932 247 248  (1890, 50228) (94822,50228)
            // 93265 249 250 (94822, 48525) (1557, 48525)
            //
            // so notch is left to right, then down a bit, then back to left
            // 
            // by inspection, possible cases:
            //  1. one corner is 248, other above and left
            //  2. one corner 249, other below and left
            // must test insides of them?!

            var ul = Inspect(248, -1, +1);
            var ll = Inspect(249, -1, -1);

            // 1468896480 too high

            // 1465767840 THIS IS!
            // 1465767840


            return Math.Max(ul,ll);

            // look over corner index to those meeting criteria, find largest contained
            long Inspect(int corner, int dx, int dy)
            {
                int n = pts.Count;
                
                var (x1,y1) = pts[corner];
                // find possible heights above this:
                
                // pts whose y val >, x val >
                var hts = pts.Where(p=>-(p.x - x1)*dx >= 0 && (p.y - y1)*dy >= 0).ToList();
                var maxht = Math.Abs(hts.Max(p => p.y*dy));
                // now find those to left of these
                // y > y1 and y < maxht && x < x1
                var possible = pts.Where(
                    p=>(p.y - y1)*dy > 0 && (p.y -maxht)*dy < 0 && -(p.x -x1)*dx < 0).ToList();

                long maxArea = 0;
                foreach (var p2 in possible)
                {
                    var p1 = pts[corner];

                    var inside = pts.Any(p=>Inside(p1,p2,p));
                    if (inside)
                    {
                        Console.WriteLine("Inside");
                        continue;
                    }

                    var (x,y) = p1 - p2;
                    long area = Math.Abs(x) + 1;
                    area *= Math.Abs(y) + 1;
                    maxArea = Math.Max(maxArea, area);
                }

                    foreach (var p2 in possible)
                {
                    var p1 = pts[corner];
                    Console.Write($"{{{{{p1.x},{p1.y}}},{{{p2.x},{p2.y}}}}},");
                }
                Console.WriteLine();
                Console.WriteLine();


                return maxArea;



                List<(int index, long area)> areas = new ();
                for (int i = 0; i < n; ++i)
                {
                    var (x2, y2) = pts[i];
                    if ((x2-x1) * dx <= 0 || (y2-y1)*dy <= 0)
                    {
                        continue;
                    }
                    var dx2 = Math.Abs(x2-x1)+1;
                    var dy2 = Math.Abs(y2 - y1)+1;
                    long area = dx2;
                    area *= dy2;
                    areas.Add((i, area));                   

                }
                // gets about 30 areas?!
                areas.Sort((a,b)=>-a.area.CompareTo(b.area));
                Console.WriteLine($"{areas.Count}: {areas[0]} {areas[20]}");
                foreach (var a in areas)
                {
                    var p1 = pts[corner];
                    var p2 = pts[a.index];
                    Console.Write($"{{{{{p1.x},{p1.y}}},{{{p2.x},{p2.y}}}}},");
                }
                Console.WriteLine();
                return 0;
            }

            

        }
        bool Inside(vec2 a, vec2 b, vec2 p)
        {
            var p1 = vec2.Min(a, b);
            var p2 = vec2.Max(a, b);
            var d1 = p - p1; // > 0
            var d2 = p - p2; // 

            return p1.x < p.x && p.x < p2.x &&
                p1.y < p.y && p.y < p2.y;

        }

        object Run1()
        {
            long answer = 0;
            // var (w,h,g) = DigitGrid();
            // var (w,h,g) = CharGrid();
            // ProcessAllLines(new() { ... regex->action list ... });
            List<vec2> pts = new();
            foreach (var line in ReadLines())
            {
                var nums = Numbers(line);
                vec2 v = new(nums[0], nums[1]);
                pts.Add(v);
            }
            int n = pts.Count;

            //foreach (var p in pts)
            //    Console.Write($"{{{p.x},{p.y}}},");
            //Console.WriteLine();

            //Console.WriteLine($"Pts {pts.Count}");

            for (int i = 0; i < n; ++i)
                for (int j = i + 1; j < n; ++j)
                {
                    var d = pts[i] - pts[j];
                    long area = Math.Abs(d.x) + 1;
                    area *= Math.Abs(d.y) + 1;
                    answer = Math.Max(answer, Math.Abs(area));
                }

            return answer;
        }

        public override object Run(bool part2)
        {
            return part2 ? Run2() : Run1();
        }
    }
}