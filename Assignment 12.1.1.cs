/* Assignment 12.1.1
Given two strings ransomNote and magazine, return true if ransomNote can be constructed by using the letters from magazine and false otherwise.
Each letter in magazine can only be used once in ransomNote.

Example 1:
Input: ransomNote = "a", magazine = "b"
Output: false

Example 2:
Input: ransomNote = "aa", magazine = "ab"
Output: false

Example 3:
Input: ransomNote = "aa", magazine = "aab"
Output: true
*/
namespace Assignment_12._1._1
{
    public class Solution
    {
        public bool CanConstruct(string ransomNote, string magazine)
        {
            var charCount = new Dictionary<char, int>();

            foreach (var c in magazine)
            {
                if (charCount.ContainsKey(c))
                    charCount[c]++;
                else
                    charCount[c] = 1;
            }

            foreach (var c in ransomNote)
            {
                if (!charCount.ContainsKey(c) || charCount[c] == 0)
                    return false;

                charCount[c]--;
            }

            return true;
        }
    }
    public class Program
    {
        public static void Main(string[] args)
        {
            var solution = new Solution();

            // Test cases
            Console.WriteLine(solution.CanConstruct("a", "b")); // Output: false
            Console.WriteLine(solution.CanConstruct("aa", "ab")); // Output: false
            Console.WriteLine(solution.CanConstruct("aa", "aab")); // Output: true
        }
    }
}