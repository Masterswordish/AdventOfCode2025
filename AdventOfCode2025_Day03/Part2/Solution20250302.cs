using System.Text;

namespace AdventOfCode2025_Day03.Part2;

public class Solution20250302
{
    private const int LoopDigits = 12;
    
    public long Solve(string[] input)
    {
        long result = 0;
                
        foreach (var line in input)
        {
            var joltage = CalculateJoltage(line);
            result += joltage;
            Console.WriteLine($"{line} provides {joltage} Joltage.");
        }

        return result;
    }

    private static long CalculateJoltage(string line)
    {
        StringBuilder resultStringBuilder = new(); 
        var listCoordinates = Helpers.CreateListCoordinates(line);
        var lengthList = listCoordinates.Count;
        var digitsLeft = LoopDigits - 1;
        var startIndex = 0;

        for (int i = 0; i < LoopDigits; i++)
        {
            var highestValidDigit = listCoordinates[startIndex..(lengthList - digitsLeft)].MaxBy(record => record.Value);
            resultStringBuilder.Append(highestValidDigit.Value);
            startIndex = highestValidDigit.Index + 1;
            digitsLeft--;
        }

        return long.Parse(resultStringBuilder.ToString());
    }
}