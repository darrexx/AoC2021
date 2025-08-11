using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AdventOfCode2021.Day07
{
public class Day07
{
private readonly List<int> _input;

public Day07()
{
    _input = File.ReadAllText("")
        .Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
}

public int Part1()
{
    var median = _input.OrderBy(x => x).ToList()[_input.Count%2 == 0 ? _input.Count/2 : (_input.Count -1) / 2];
    var fuelCost = _input.Sum(x => Math.Abs(x - median));
    return fuelCost;
}

public int Part2()
{
    var fuelCosts = new List<int>();
    for (var i = 0; i <= _input.Max(); i++)
    {
        fuelCosts.Add(_input.Select(x => Enumerable.Range(1, Math.Abs(i - x)).Sum()).Sum());
    }

    return fuelCosts.Min();
}
}
}