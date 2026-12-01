using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace AdventCode2021
{
    internal class Day8: AoCBase<long>
    {
        public Day8(string fileName) : base(fileName)
        {
        }


        public override long Part1()
        {
            long result = 0;
            foreach (var l in inputContent) 
            {
                string output = l.Split(" | ")[1];
                foreach (var c in output.Split(" ")) 
                    if (c.Length == 2 || c.Length == 4 || c.Length == 3 || c.Length == 7) result++;
            }
            return result;
        }

        public override long Part2()
        {
            long result = 0;
            return result;
        }
    }
}
