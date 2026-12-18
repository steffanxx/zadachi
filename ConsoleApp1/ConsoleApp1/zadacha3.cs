using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class zadacha3
    {
        static void Main()
        {
            string s = Console.ReadLine();
            string l = Console.ReadLine();

            if (string.IsNullOrEmpty(s) || string.IsNullOrEmpty(l) || s.Length != l.Length)
            {
                Console.WriteLine("NO");
                return;
            }

            char[] sChars = s.ToCharArray();
            char[] lChars = l.ToCharArray();

            Array.Sort(sChars);
            Array.Sort(lChars);

            bool isAnagram = sChars.SequenceEqual(lChars);
            
            if (isAnagram)
            {
                Console.WriteLine("YES");
            }
            else
            {
                Console.WriteLine("NO");
            }
        }
    }
}
