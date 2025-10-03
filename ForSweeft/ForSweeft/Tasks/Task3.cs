using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForSweeft.Tasks
{
    public class Task3
    {
        public static int NotContains(int[] array)
        {
            HashSet<int> set = new HashSet<int>();

            foreach (var num in array)
            {
                if (num > 0)
                    set.Add(num);
            }

            int candidate = 1;

            while (true)
            {
                if (!set.Contains(candidate))
                    return candidate;
                candidate++;
            }
        }
    }
}
