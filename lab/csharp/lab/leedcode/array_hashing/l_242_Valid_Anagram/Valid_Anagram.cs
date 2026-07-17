using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Lab.leedcode.array_hashing.l_242_Valid_Anagram
{
    public class Valid_Anagram
    {
        public static void Run()
        {
            string s = "xxb";
            string t = "xxc";
            bool result = IsAnagram(s, t);
            Console.WriteLine(result); // Output: true
        }

        public static bool IsAnagram(string s, string t)
        {
            if(s.Length != t.Length)
            {
                return false;
            }

            int[] count = new int[26];

            foreach (int c in s)
            {
                count[c - 'a']++;
            }

            foreach (int c in t)
            {
                count[c - 'a']--;

                if(count[c - 'a'] < 0)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
