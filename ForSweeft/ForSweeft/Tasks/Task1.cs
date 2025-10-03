using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForSweeft.Tasks
{
    public class Task1
    {
        public static bool sPalindrome(string text)
        {
            if (string.IsNullOrEmpty(text)) return false;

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
    }
}



//public static bool sPalindrome(string text)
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
//        } // tu "",.{}? da eseni ar sheushlis xels rom ikos palindromi winadadebebshi mashin es kodi tuarada is meore romelic realurad maqvs gashvebuli 