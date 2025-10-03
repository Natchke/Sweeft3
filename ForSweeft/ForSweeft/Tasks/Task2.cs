using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForSweeft.Tasks
{
    public class Task2
    {
        public static int MinSplit(int amount)
        {
            if (amount < 0) throw new ArgumentException("Amount cannot be negative");

            int[] coins = { 50, 20, 10, 5, 1 };
            int count = 0;

            foreach (int coin in coins)
            {
                count += amount / coin;
                amount %= coin;
            }

            return count;
        }
    }
}
