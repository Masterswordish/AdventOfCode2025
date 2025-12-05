namespace AdventOfCode2025_Day03.Part2;

public class Solution20250302
{
    public long Solve(string[] input)
    {
        var result = 0;
        
        foreach (var line in input)
        {
            var joltage = CalculateJoltage(line);
            result += joltage;
            Console.WriteLine($"{line} provides {joltage} Joltage.");
        }

        return result;
    }

    private int CalculateJoltage(string line)
    {
        throw new NotImplementedException();
    }
}