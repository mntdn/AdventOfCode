using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EverybodyCodes2026
{
    internal abstract class ECBase<T>
    {
        public List<string> inputContent { get; set; }
        protected ECBase(string fileName) 
        {
            inputContent = File.ReadAllLines(fileName, Encoding.UTF8).ToList();
        }
        abstract public T Part1();
        abstract public T Part2();
        abstract public T Part3();
    }
}
