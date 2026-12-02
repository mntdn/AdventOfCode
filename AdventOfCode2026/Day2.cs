using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventCode2026
{
    internal class Day2: AoCBase<long>
    {
        public Day2(string fileName) : base(fileName)
        {
        }

        public override long Part1()
        {
            long result = 0;
            string pattern = "roygbv";
            Dictionary<string, int> patValue = new Dictionary<string, int>();
            for (var i = 0; i < pattern.Length; i++) patValue.Add(pattern[i].ToString(), i + 1);
            string curPos = "r";
            foreach (var l in inputContent)
            {
                foreach(var waypoint in l)
                {
                    var d = patValue[waypoint.ToString()] - patValue[curPos];
                    if (d == 0) d = pattern.Length;
                    else if (d < 0) d = pattern.Length - patValue[curPos] + patValue[waypoint.ToString()];
                    result += d;
                    curPos = waypoint.ToString();
                }
            }
            return result;
        }

        private int findFirstPos(List<char> source, char search, int startPos)
        {
            int result = -1;
            for(var i = startPos; i < source.Count(); i++) 
                if (source[i] == search) return i;
            return result;
        }

        public override long Part2()
        {
            long result = 0;
            string pattern = "roygbv";
            Dictionary<string, int> patValue = new Dictionary<string, int>();
            for (var i = 0; i < pattern.Length; i++) patValue.Add(pattern[i].ToString(), i + 1);
            foreach (var l in inputContent)
            {
                List<char> newRoute = l.ToList();
                for (var i = 0; i < l.Length; i++)
                {
                    string newPattern = i == 0 ? "r" : newRoute[i-1].ToString();
                    int pos = patValue[newPattern] - 1;
                    for (var p = 0; p < pattern.Length - 1; p++)
                    {
                        pos--;
                        if(pos < 0)
                            newPattern += pattern[pattern.Length + pos].ToString();
                        else
                            newPattern += pattern[pos].ToString();
                    }
                    // après ça, newPattern contient le pattern réordonné en commençant par
                    // la position la plus lointaine
                    foreach(var pc in newPattern)
                    {
                        var posFirst = findFirstPos(newRoute, pc, i);
                        if (posFirst >= 0)
                        {
                            // on a trouvé notre route la plus chère, on modifie la route et on passe à la prochaine étape
                            char curEtape = newRoute[i];
                            newRoute[i] = newRoute[posFirst];
                            newRoute[posFirst] = curEtape;
                            break;
                        }
                    }
                }
                string curPos = "r";
                foreach (var waypoint in newRoute)
                {
                    var d = patValue[waypoint.ToString()] - patValue[curPos];
                    if (d == 0) d = pattern.Length;
                    else if (d < 0) d = pattern.Length - patValue[curPos] + patValue[waypoint.ToString()];
                    result += d;
                    curPos = waypoint.ToString();
                }
            }
            return result;
        }
    }
}
