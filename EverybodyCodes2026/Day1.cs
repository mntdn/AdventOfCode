using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EverybodyCodes2026
{
    internal class Day1: ECBase<long>
    {
        public Day1(string fileName) : base(fileName)
        {
        }

        public override long Part1()
        {
            long result = 0;
            foreach (var l in inputContent)
            {
                List<int> pines = l.Split(",").Select(c => int.Parse(c)).ToList();
                List<int> squares = new List<int>();
                for (int i = 1; i < 400; i++) squares.Add(i * i);
                foreach (var p in pines)
                {
                    var i = 0;
                    for (; i < squares.Count(); i++)
                        if (squares[i] >= p) break;
                    int toAdd = 0;
                    if (squares[i] == p) continue;
                    else if (squares[i] > p) toAdd = squares[i] - p;
                    result += toAdd;
                    //Console.Write($"({p}) {toAdd},");
                }
            }
            return result;
        }

        public override long Part2()
        {
            long result = 0;
            foreach (var l in inputContent)
            {
                List<int> pines = l.Split(",").Select(c => int.Parse(c)).ToList();
                List<int> squares = new List<int>();
                for (int i = 3; i < 5000; i++) squares.Add((i * 2)+((i-2) * 2));
                foreach (var p in pines)
                {
                    var i = 0;
                    for (; i < squares.Count(); i++)
                        if (squares[i] >= p) break;
                    int toAdd = 0;
                    if (squares[i] == p) continue;
                    else if (squares[i] > p) toAdd = squares[i] - p;
                    result += toAdd;
                    //Console.Write($"({p}) {toAdd},");
                }
            }
            return result;
        }

        public override long Part3()
        {
            long result = 0;
            foreach (var l in inputContent)
            {
                List<int> pines = l.Split(",").Select(c => int.Parse(c)).ToList();
                List<int> squares = new List<int>();
                for (int i = 3; i < 5000; i+=2) squares.Add((i * i)-1);
                foreach (var p in pines)
                {
                    var i = 0;
                    for (; i < squares.Count(); i++)
                        if (squares[i] >= p) break;
                    int toAdd = 0;
                    if (squares[i] == p) continue;
                    else if (squares[i] > p) toAdd = squares[i] - p;
                    result += toAdd;
                    //Console.Write($"({p}) {toAdd},");
                }
            }
            return result;
        }
    }
}
