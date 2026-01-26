using System.Net;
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
        }

        return result;
    }

    private static long CalculateJoltage(string line)
    {
        StringBuilder resultStringBuilder = new(); 
        var listCoordinates = Helpers.CreateListCoordinates(line);
        var lengthList = listCoordinates.Count;
        var digitsLeft = LoopDigits - 1;
        var start = 0;

        for (var i = 0; i < LoopDigits; i++)
        {
            var highestValidDigit = new ListCoordinate();
            // for loop over 1st -> final goalpost
            for (var currentIndex = start; currentIndex < lengthList - digitsLeft; currentIndex++)
            {
                var coordinateToCheck = listCoordinates[currentIndex];
                
                if (coordinateToCheck.Value > highestValidDigit.Value)
                {
                    highestValidDigit = coordinateToCheck;
                    if (highestValidDigit.Value == 9) break;
                }
            }
            
            resultStringBuilder.Append(highestValidDigit.Value);
            start = highestValidDigit.Index + 1;
            digitsLeft--;
        }

        return long.Parse(resultStringBuilder.ToString());
    }
}