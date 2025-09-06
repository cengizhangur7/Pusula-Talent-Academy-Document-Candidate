using System.Linq;
using System.Text.Json;
using System.Collections.Generic;

public static class LongestVowelSubsequenceSolver
{
    // This method finds the longest consecutive vowel subsequence in each word
    // and returns a JSON array of objects containing the word, sequence, and length
    public static string LongestVowelSubsequenceAsJson(List<string> words)
    {
        // Define vowels
        HashSet<char> vowels = new HashSet<char>{'a','e','i','o','u','A','E','I','O','U'};

        // If input is null or empty, return empty JSON array
        if(words == null || words.Count == 0)
        {
            return JsonSerializer.Serialize(new List<object>());
        }

        var result = new List<object>();

        foreach(var word in words)
        {
            string longestSeq = "";
            string currentSeq = "";

            foreach(var c in word)
            {
                if(vowels.Contains(c))
                {
                    currentSeq += c;
                    if(currentSeq.Length > longestSeq.Length)
                        longestSeq = currentSeq;
                }
                else
                {
                    currentSeq = "";
                }
            }

            result.Add(new {
                word = word,
                sequence = longestSeq,
                length = longestSeq.Length
            });
        }

        return JsonSerializer.Serialize(result);
    }
}
