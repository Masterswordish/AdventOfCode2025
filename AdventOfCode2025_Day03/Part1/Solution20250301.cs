namespace AdventOfCode2025_Day03.Part1;

public class Solution20250301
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
        var intList = new List<ArrayCoordinate>();
        var index = 0;
        
        foreach (var character in line)
        {
            intList.Add(new ()
            {
                Value = character - '0',
                Index = index
            });
            
            index++;
        }
        
        var lengthList = intList.Count;
        
        //Ignore last digit since that won't be the highest joltage ever
        var firstDigit = intList[..(lengthList - 1)].MaxBy(record => record.Value);

        //Get first instance within the row to maximize odds of high second digit
        var firstCoordinate = intList
            .Where(coordinate => coordinate.Value == firstDigit.Value)
            .OrderBy(coordinate => coordinate.Index)
            .First();

        //Get maximum second digit and return the sum
        return firstCoordinate.Value * 10 +
               intList[(firstCoordinate.Index + 1)..].MaxBy(coordinate => coordinate.Value).Value;
    }
}

public record ArrayCoordinate
{
    public int Value { get; set; }
    public int Index { get; set; }
}