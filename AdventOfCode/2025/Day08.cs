

namespace Lomont.AdventOfCode._2025
{
    internal class Day08 : AdventOfCode
    {
        object Run2()
        {
            checked
            {
                long answer = 0;
                List<(long x, long y, long z)> coords = new(); // coords
                foreach (var line in ReadLines())
                {
                    var nums = Numbers(line);
                    coords.Add((nums[0], nums[1], nums[2]));
                }
                List<(int i, int j, long d)> dists = new(); //i,j,dist
                var n = coords.Count;
                for (int i = 0; i < n; ++i)
                    for (int j = i + 1; j < n; ++j)
                    {
                        var (x1, y1, z1) = coords[i];
                        var (x2, y2, z2) = coords[j];
                        var (dx, dy, dz) = (x1 - x2, y1 - y2, z1 - z2);
                        var d = dx * dx + dy * dy + dz * dz;
                        dists.Add((i, j, d));
                    }
                dists.Sort((a, b) => a.d.CompareTo(b.d));

                DisjointSetUBR ds = new DisjointSetUBR(coords.Count);
                for (int i = 0; i < coords.Count; ++i)
                    ds.MakeSet(i);

                int k = 0;
                while (true)
                {
                    var (i, j, d) = dists[k];
                    ds.Union(i + 1, j + 1);
                    var circuits = GetP();
                    if (circuits.Count == 1)
                    {
                        var (x1,y1,z1) = coords[i];
                        var (x2, y2, z2) = coords[j];
                        return x1 * x2;
                    }
                    k++;
                }

                //var circuits = GetP();
                //var lengths = circuits.Select(lst => lst.Count).OrderBy(answer => -answer).ToList();

                List<List<int>> GetP()
                {
                    // now find parents of all, 
                    Dictionary<int, List<int>> circuits = new();
                    for (int i = 0; i < coords.Count; ++i)
                    {
                        int p = ds.Find(i + 1);
                        if (!circuits.ContainsKey(p))
                        {
                            circuits.Add(p, new List<int>());
                        }
                        circuits[p].Add(i);
                    }
                    return circuits.Values.ToList();
                }

                checked
                {
                    // 57970 
                    //return lengths[0] * lengths[1] * lengths[2];
                }

                return answer;
            }
        }

        object Run1()
        {
            checked
            {
                long answer = 0;
                List<(long x, long y, long z)> coords = new(); // coords
                foreach (var line in ReadLines())
                {
                    var nums = Numbers(line);
                    coords.Add((nums[0], nums[1], nums[2]));
                }
                List<(int i, int j, long d)> dists = new(); //i,j,dist
                var n = coords.Count;
                for (int i = 0; i < n; ++i)
                    for (int j = i + 1; j < n; ++j)
                    {
                        var (x1, y1, z1) = coords[i];
                        var (x2, y2, z2) = coords[j];
                        var (dx, dy, dz) = (x1 - x2, y1 - y2, z1 - z2);
                        var d = dx * dx + dy * dy + dz * dz;
                        dists.Add((i, j, d));
                    }
                dists.Sort((a, b) => a.d.CompareTo(b.d));

                DisjointSetUBR ds = new DisjointSetUBR(coords.Count);
                for (int i = 0; i < coords.Count; ++i)
                    ds.MakeSet(i);

                // merge them
                int count = 1000; // number of merges
                for (int k = 0; k < count; ++k)
                {
                    var (i, j, d) = dists[k];
                    ds.Union(i+1, j+1);
                }

                var circuits = GetP();
                var lengths = circuits.Select(lst => lst.Count).OrderBy(answer => -answer).ToList();

                List<List<int>> GetP()
                {
                    // now find parents of all, 
                    Dictionary<int, List<int>> circuits = new();
                    for (int i = 0; i < coords.Count; ++i)
                    {
                        int p = ds.Find(i + 1);
                        if (!circuits.ContainsKey(p))
                        {
                            circuits.Add(p, new List<int>());
                        }
                        circuits[p].Add(i);
                    }
                    return circuits.Values.ToList();
                }

                checked
                {
                    // 57970 
                    return lengths[0] * lengths[1] * lengths[2];
                }

                return answer;
            }
#if false



            // item i is in circuit j
            Dictionary<int, HashSet<int>> where = new();
            for (int k = 0; k < count; ++k)
            {
                var connection = dists[k];
                Join(connection.x, connection.y);
            }

            HashSet<string> circuits = new();
            foreach (var h in where.Values)
            {
                var order = h.OrderBy(a => a).Select(a => a.ToString())
                    .Aggregate((a, b) => a + "_" + b);
                circuits.Add(order);    
            }
            Console.WriteLine($"count {circuits.Count}");
            foreach (var h in circuits)
                Console.WriteLine(h);


            Console.WriteLine($"{dists[0]} -> {dists[1]}");
            return answer;

            void Join(int i, int j)
            {
                if (where.ContainsKey(i) && where.ContainsKey(j))
                {
                    var s1 = where[i];
                    var s2 = where[j];
                    foreach (var s in s2)
                        s1.Add(s);
                    where[i] = where[j] = s1;
                }
                else if (where.ContainsKey(i))
                {
                    where[i].Add(j);
                    where.Add(j, where[i]);
                }
                else if (where.ContainsKey(j))
                {
                    where[j].Add(i);
                    where.Add(i, where[j]);
                }
                else
                {
                    var h = new HashSet<int>();
                    h.Add(i);
                    h.Add(j);
                    where.Add(i, h);
                    where.Add(j, h);
                }
            }
#endif

        }

        public override object Run(bool part2)
        {
            return part2 ? Run2() : Run1();
        }

       
        class DisjointSetUBR
        {
            int[] parent;
            int[] rank; // height of tree

            public DisjointSetUBR(int numItems)
            {
                parent = new int[numItems + 1];
                rank = new int[numItems + 1];
            }

            public void MakeSet(int i)
            {
                parent[i] = i;
            }

            public int Find(int i)
            {
                while (i != parent[i]) // If i is not root of tree we set i to his parent until we reach root (parent of all parents)
                {
                    i = parent[i];
                }
                return i;
            }

            // Path compression, O(log*n). For practical values of n, log* n <= 5
            public int FindPath(int i)
            {
                if (i != parent[i])
                {
                    parent[i] = FindPath(parent[i]);
                }
                return parent[i];
            }

            public void Union(int i, int j)
            {
                int i_id = Find(i); // Find the root of first tree (set) and store it in i_id
                int j_id = Find(j); // // Find the root of second tree (set) and store it in j_id

                if (i_id == j_id) // If roots are equal (they have same parents) than they are in same tree (set)
                {
                    return;
                }

                if (rank[i_id] > rank[j_id]) // If height of first tree is larger than second tree
                {
                    parent[j_id] = i_id; // We hang second tree under first, parent of second tree is same as first tree
                }
                else
                {
                    parent[i_id] = j_id; // We hang first tree under second, parent of first tree is same as second tree
                    if (rank[i_id] == rank[j_id]) // If heights are same
                    {
                        rank[j_id]++; // We hang first tree under second, that means height of tree is incremented by one
                    }
                }
            }
        }

    }
}