using System.Linq;
using System.Text.Json;
using System.Collections.Generic;

public static class MaxIncreasingSubArraySolver
{
    // This method finds the consecutive increasing subarray with the maximum sum
    // and returns it as a JSON string
    public static string MaxIncreasingSubArrayAsJson(List<int> numbers)
    {
        // If input list is null or empty, return empty JSON array
        if (numbers == null || numbers.Count == 0)
        {
            return JsonSerializer.Serialize(new List<int>());
        }

        List<int> maxSubArray = new List<int>();
        int maxSum = int.MinValue;

        List<int> currentSubArray = new List<int>();
        int currentSum = 0;

        for (int i = 0; i < numbers.Count; i++)
        {
            if (currentSubArray.Count == 0 || numbers[i] > currentSubArray.Last())
            {
                // Continue the increasing subarray
                currentSubArray.Add(numbers[i]);
                currentSum += numbers[i];
            }
            else
            {
                // Check if the current subarray has the maximum sum
                if (currentSum > maxSum)
                {
                    maxSum = currentSum;
                    maxSubArray = new List<int>(currentSubArray);
                }

                // Start a new subarray
                currentSubArray.Clear();
                currentSubArray.Add(numbers[i]);
                currentSum = numbers[i];
            }
        }

        // Final check after loop
        if (currentSum > maxSum)
        {
            maxSum = currentSum; // ensure maxSum updated
            maxSubArray = new List<int>(currentSubArray);
        }

        return JsonSerializer.Serialize(maxSubArray);
    }
}
