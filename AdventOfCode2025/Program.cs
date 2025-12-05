// See https://aka.ms/new-console-template for more information

using AdventOfCode2025_Day03.Part2;

const int day = 3;
var input = File.ReadAllLines($"Inputs/day{day:D2}.txt");
var solution = new Solution20250302();
var answer = solution.Solve(input);

Console.WriteLine($"The answer to day {day} part 1 is: {answer}");