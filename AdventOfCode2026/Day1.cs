using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventCode2026
{
    internal class Day1: AoCBase<long>
    {
        public Day1(string fileName) : base(fileName)
        {
        }

        public override long Part1()
        {
            long result = 0;
            Dictionary<int, int> crates = new Dictionary<int, int>();
            foreach (var l in inputContent)
            {
                int c = int.Parse(l);
                if(crates.ContainsKey(c)) crates[c]++;
                else crates.Add(c, 1);
            }
            var top3 = crates.OrderByDescending(c => c.Value).Take(3);
            result = top3.Aggregate(1, (c, d) => c * d.Key);
            return result;
        }

        public override long Part2()
        {
            long result = 0;
            Dictionary<int, int> crates = new Dictionary<int, int>();
            foreach (var l in inputContent)
            {
                int c = int.Parse(l);
                if (crates.ContainsKey(c)) crates[c]++;
                else crates.Add(c, 1);
            }
            var top3 = crates.OrderBy(c => c.Value).Take(3);
            result = top3.Aggregate(1, (c, d) => c * d.Key);
            return result;
        }
    }
}
