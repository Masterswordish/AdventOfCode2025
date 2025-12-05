namespace AdventOfCode2025_Day03;

public static class Helpers
{
    public static List<ListCoordinate> CreateListCoordinates(string line)
    {
        var intList = new List<ListCoordinate>();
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

        return intList;
    }
}