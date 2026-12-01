using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace AdventCode2021
{
    internal class Day7: AoCBase<long>
    {
        public Day7(string fileName) : base(fileName)
        {
        }


        public override long Part1()
        {
            long result = long.MaxValue;
            List<int> positions = inputContent[0].Split(",").Select(i => int.Parse(i)).ToList();
            int max = positions.Max();
            for (int i = 0; i <= max; i++)
            {
                long cost = positions.Select(_ => Math.Abs(_ - i)).Sum();
                if (cost < result) result = cost;
            }
            return result;
        }

        public override long Part2()
        {
            long result = long.MaxValue;
            List<int> positions = inputContent[0].Split(",").Select(i => int.Parse(i)).ToList();
            int max = positions.Max();
            for (int i = 0; i <= max; i++)
            {
                long cost = positions.Select(_ => (Math.Abs(_ - i) * (Math.Abs(_ - i) + 1))/2).Sum();
                if (cost < result) result = cost;
            }
            return result;
        }
    }
}
