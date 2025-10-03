//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ForSweeft
//{
//    public static class Tasks
//    {
//        public static bool sPalindrome(string text)
//        {
//            if (text == null) return false;


//            var filtered = text
//                .Where(char.IsLetterOrDigit)
//                .Select(char.ToLowerInvariant)
//                .ToArray();

//            int n = filtered.Length;
//            if (n == 1) return true;
//            if (n == 0) return false;

//            bool isPalindrome = true;

//            Parallel.For(0, n / 2, (i, state) =>
//            {
//                if (filtered[i] != filtered[n - 1 - i])
//                {
//                    isPalindrome = false;
//                    state.Stop(); 
//                }
//            });

//            return isPalindrome;
//        }


//    }
//}

using System;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

public static class Tasks
{
    public static bool sPalindrome(string text)
    {
        if (string.IsNullOrEmpty(text)) return false;

        // Normalize: lowercase + remove only spaces
        var normalized = text
            .Where(c => c != ' ')
            .Select(char.ToLowerInvariant)
            .ToArray();

        int n = normalized.Length;
        if (n <= 1) return true;

        bool isPalindrome = true;
        object lockObj = new object();

        Parallel.For(0, n / 2, (i, state) =>
        {
            if (normalized[i] != normalized[n - 1 - i])
            {
                lock (lockObj)
                {
                    isPalindrome = false;
                }
                state.Stop();
            }
        });

        return isPalindrome;
    }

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
    public static int CountVariants(int stairCount)
    {
        if (stairCount < 0)
            throw new ArgumentException("stairCount cannot be negative");

        if (stairCount == 0) return 1;
        if (stairCount == 1) return 1;
        if (stairCount == 2) return 2;

        int prev2 = 1; 
        int prev1 = 2; 
        int current = 0;

        for (int i = 3; i <= stairCount; i++)
        {
            current = prev1 + prev2;
            prev2 = prev1;
            prev1 = current;
        }

        return current;
    }


}
