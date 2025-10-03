using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForSweeft.Tasks
{
    public class Task4
    {
        public static bool IsProperly(string sequence)
        {
            if (string.IsNullOrWhiteSpace(sequence)) return false;

            int openCount = 0;

            foreach (char c in sequence)
            {
                if (c == '(')
                {
                    openCount++;
                }
                else if (c == ')')
                {
                    openCount--;

                    if (openCount < 0)
                    {

                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }

            return openCount == 0;
        }
    }
}
