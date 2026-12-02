

using System.Data.SqlTypes;
using System.Drawing;

namespace Lomont.AdventOfCode._2025
{
    internal class Day10 : AdventOfCode
    {

        // part 2 - did with python, PULP
        // answer 18273, could try Z3
        // todo - way to do in here directly?

        string Key(List<long> vals)
        {
            return vals.Aggregate("", (a, b) => a+"_"+b);
        }
        long FewestPresses2(Machine m)
        {
            // depth first search, toggle
            // state is: depth, current state
            Queue<(int depth, List<long> vals)> nextState = new();
            List<long> vals = new();
            foreach (var j in m.joltage) vals.Add(0);
            nextState.Enqueue((0, vals));

            HashSet<string> processed = new();

            while (nextState.Count > 0)
            {
                var (d, s) = nextState.Dequeue();
                bool solved = true;
                for (int i = 0; i < m.joltage.Count; i++)
                {
                    solved &= m.joltage[i] == s[i];
                }
                if (solved)
                    return d;
                var key = Key(s);
                if (processed.Contains(key))
                    continue;
                processed.Add(key);
                foreach (var w in m.wiring)
                {
                    var s2 = new List<long>();
                    s2.AddRange(s);
                    bool bad = false;
                    for (int k = 0; k < w.Count; k++)
                    {
                        s2[(int)w[k]]++;
                        bad |= s2[k] > m.joltage[k];
                    }
                    if (!bad)
                        nextState.Enqueue((d + 1, s2));
                }
            }
            throw new Exception("None found");
        }

        void mma(Machine m)
        { //write as Ax=b integers
            var n = m.joltage.Count;
            foreach (var w in m.wiring)
            {
                var v = new List<int>();
                for (int j = 0; j < n; j++)
                    v.Add(0);
                foreach (var s in w)
                    v[(int)s] = 1;
                Console.Write("{");
                for (int j = 0; j < n; ++j)
                {
                    Console.Write($"{v[j]}");
                    if (j != n - 1)
                        Console.Write(",");
                }
                Console.Write("},");
            }
            Console.WriteLine();
            Console.Write("{");
            foreach (var v in m.joltage)
            {
                Console.Write($"{v},"); 
            }
            Console.Write("}");
            Console.WriteLine();

        }
        object Run2()
        {
            long answer = 0;
            var ms = new List<Machine>();
            foreach (var line in ReadLines())
            {
                var l = line.Split(' ');
                Machine m = new();
                string ll = l[0];
                for (int i = 1; i < ll.Length - 1; ++i)
                {
                    if (ll[i] == '#')
                        m.lights |= 1UL << i - 1;
                }
                Console.WriteLine($"Len {ll.Length}");
                for (int i = 1; i < l.Length - 1; i++)
                {
                    var n = Numbers64(l[i]);
                    m.wiring.Add(n.ToList());
                }
                m.joltage = Numbers64(l[l.Length - 1]);

                foreach (var w in m.wiring)
                {
                    ulong v = 0;
                    for (int i = 0; i < w.Count; ++i)
                        v |= 1UL << (int)w[i];
                    m.toggle.Add(v);
                }

                ms.Add(m);
            }
            //return bnb(ms);

            mma(ms[0]);
            return 0;
            foreach (var m in ms)
            {

                answer += FewestPresses2(m);
                Console.WriteLine(answer);
            }

            return answer;
        }

        class Machine
        {
            public ulong lights = 0;
            public List<List<long>> wiring = new();
            public List<ulong> toggle= new();
            public List<long> joltage;
        }

        long FewestPresses(Machine m)
        {
            // depth first search, toggle
            // state is: depth, current state
            Queue < (int depth, ulong state) > nextState = new();
            nextState.Enqueue((0,0));

            HashSet<(int depth, ulong state)> processed= new();

            while (nextState.Count>0)
            {
                var (d,s) = nextState.Dequeue();
                if (s == m.lights)
                    return d;
                if (processed.Contains((d,s)))
                    continue;
                foreach (var t in m.toggle)
                {
                    nextState.Enqueue((d+1,s^t));
                }
            }
            throw new Exception("None found");
        }

        object Run1()
        {
            long answer = 0;
            var ms = new List<Machine>();
            foreach (var line in ReadLines())
            {
                var l = line.Split(' ');
                Machine m = new();
                string ll = l[0];
                for(int i = 1; i < ll.Length-1; ++i)
                {
                    if (ll[i] == '#')
                        m.lights |= 1UL << i-1;
                }
                for (int i = 1; i < l.Length-1; i++) {
                    var n = Numbers64(l[i]);
                    m.wiring.Add(n.ToList());
                }
                m.joltage = Numbers64(l[l.Length-1]);

                foreach (var w in m.wiring)
                {
                    ulong v = 0;
                    for (int i = 0; i < w.Count; ++i)
                        v |= 1UL << (int)w[i];
                    m.toggle.Add(v);
                }

                ms.Add(m);
            }
            foreach (var m in ms)
                answer += FewestPresses(m);

            return answer;
        }

        public override object Run(bool part2)
        {
            return part2 ? Run2() : Run1();
        }
#if false

        long bnb(List<Machine> ms)
        {
            long p2 = 0;
            foreach (var m in ms)
            {
                // p = wirings, c=joltage
                int n = m.wiring.Count;
                var q = m.wiring;
                var c = m.joltage;
                var A = new int[2 * n + q.Count][];
                for (var j = 0; j < 2*n+q.Count; ++j)
                {
                    A[j] = new int[-~q.Count];
                }
                for (int i = 0; i < q.Count; ++i)
                {
                    A[^(-~i)][i] = -1;
                    foreach (var e in q[i])
                    {
                        A[e][i] = 1;
                        A[e + n][i] = -1;
                    }
                }
                for (int i = 0; i < n; ++i)
                {
                    A[i][^-1] = (int)c[i];
                    A[i + n][^-1] = (int)-c[i];
                }
                p2 += f(A);
            }

            /*
    A = [[0]*-~len(p) for _ in range(2*n+len(p))]
    for i in range(len(q)):
        A[~i][i] = -1
        for e in q[i]:
            A[e][i] = 1; A[e+n][i] = -1
    for i in range(n):
        A[i][-1] = c[i]; A[i+n][-1] = -c[i]
    p2 += f(A)

             
             */


            return -123;
            long f(int[][] A)
            {
                return -11;
                /*
                def f(A):
                    n = len(A[0])-1
                    bval = float('inf')
                    bsol = None
                    def branch(A):
                        nonlocal bval, bsol

                        val, x = simplex(A, [1]*n)
                        if val+EPS >= bval or val == -INF:
                            return

                        k, v = next(((i, int(e)) for i,e in enumerate(x) if abs(e-round(e))>EPS), (-1, 0))
                        if k == -1:
                            if val+EPS < bval:
                                bval, bsol = val, [*map(round, x)]
                        else:
                            s = [0]*n+[v]; s[k] = 1
                            branch(A+[s])
                            s = [0]*n+[~v]; s[k] = -1
                            branch(A+[s])
                    branch(A)
                    return round(bval) */
            }
        }

#if false
INF = float('inf'); EPS = 1e-9
def simplex(A, C):
    def pivot(r, s):
        k = 1/D[r][s]
        for i in range(m+2):
            if i == r: continue
            for j in range(n+2):
                if j != s: D[i][j] -= D[r][j]*D[i][s]*k
        for i in range(n+2): D[r][i] *= k
        for i in range(m+2): D[i][s] *= -k
        D[r][s] = k; B[r], N[s] = N[s], B[r]
    def find(p):
        while True:
            if D[m+p][s:=min((i for i in range(n+1) if p or N[i] != -1), key=lambda x: (D[m+p][x], N[x]))] > -EPS: return 1
            if (r:=min((i for i in range(m) if D[i][s] > EPS), key=lambda x: (D[x][-1]/D[x][s], B[x]), default=-1)) == -1: return 0
            pivot(r, s)
    m = len(A); n = len(A[0])-1; N = [*range(n), -1]; B = [*range(n, n+m)]; D = [*([*A[i], -1] for i in range(m)), C+[0]*2, [0]*(n+2)]
    for i in range(m): D[i][-2], D[i][-1] = D[i][-1], D[i][-2]
    D[-1][n] = 1; r = min(range(m), key=lambda x: D[x][-1])
    if D[r][-1] < -EPS and (pivot(r, n) or not find(1) or D[-1][-1] < -EPS):
        return -INF, None
    for i in range(m): B[i] == -1 and pivot(i, min(range(n), key=lambda x: (D[i][x], N[x])))
    if find(0):
        x = [0]*n
        for i in range(m):
            if 0 <= B[i] < n: x[B[i]] = D[i][-1]
        return sum(C[i]*x[i] for i in range(n)), x
    else:
        return -INF, None

def f(A):
    n = len(A[0])-1
    bval = float('inf')
    bsol = None
    def branch(A):
        nonlocal bval, bsol

        val, x = simplex(A, [1]*n)
        if val+EPS >= bval or val == -INF:
            return

        k, v = next(((i, int(e)) for i,e in enumerate(x) if abs(e-round(e))>EPS), (-1, 0))
        if k == -1:
            if val+EPS < bval:
                bval, bsol = val, [*map(round, x)]
        else:
            s = [0]*n+[v]; s[k] = 1
            branch(A+[s])
            s = [0]*n+[~v]; s[k] = -1
            branch(A+[s])
    branch(A)
    return round(bval)

p1 = p2 = 0
for l in open(0):
    m, *p, c = l.split()
    n = len(m)-2
    q = [*map(lambda x: eval(x[:-1]+',)'), p)]
    c = [*map(int, c[1:-1].split(','))]

// Part 1: bitmask BFS
    B = [-1]*(1<<n); B[0] = 0    
    p = [*map(lambda x: sum(1<<i for i in x), q)]
    m = int(m[-2:0:-1].replace('#', '1').replace('.', '0'), 2)
    Q = [0]
    for u in Q:
        for v in p:
            if ~B[u^v]: continue
            B[u^v] = B[u]+1; Q.append(u^v)
    p1 += B[m]

// Part 2: branch-and-bound ILP
    A = [[0]*-~len(p) for _ in range(2*n+len(p))]
    for i in range(len(q)):
        A[~i][i] = -1
        for e in q[i]:
            A[e][i] = 1; A[e+n][i] = -1
    for i in range(n):
        A[i][-1] = c[i]; A[i+n][-1] = -c[i]
    p2 += f(A)
print('Part 1:', p1)
print('Part 2:', p2)
#endif
#endif


    }
}