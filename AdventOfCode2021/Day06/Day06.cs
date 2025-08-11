using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AdventOfCode2021.Day06
{
public class Day06
{
private readonly List<Fish> _input;
private Dictionary<int,long> _input2;


public Day06()
{
    _input = File.ReadAllText("")
        .Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).Select(x => new Fish(x)).ToList();
    _input2 = File.ReadAllText("")
        .Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).GroupBy(x => x)
        .ToDictionary(x => x.Key, x => (long)x.Count());
}


public int Part1()
{
    foreach (var _ in Enumerable.Range(1, 80))
    {
        var newFishes = _input.Select(x => x.NewDay()).Where(x => x is not null).ToList();
        _input.AddRange(newFishes);
    }

    return _input.Count;
}

public long Part2()
{
    foreach (var _ in Enumerable.Range(1, 256))
    {
        _input2 = NewDay(_input2);
    }

    return _input2.Values.Sum();
}

private static Dictionary<int, long> NewDay(IReadOnlyDictionary<int, long> input2)
{
    return new Dictionary<int, long>
    {
        {
            0, input2.GetValueOrDefault(1)
        },
        {
            1, input2.GetValueOrDefault(2)
        },
        {
            2, input2.GetValueOrDefault(3)
        },
        {
            3, input2.GetValueOrDefault(4)
        },
        {
            4, input2.GetValueOrDefault(5)
        },
        {
            5, input2.GetValueOrDefault(6)
        },
        {
            6, input2.GetValueOrDefault(0) + input2.GetValueOrDefault(7)
        },
        {
            7, input2.GetValueOrDefault(8)
        },
        {
            8, input2.GetValueOrDefault(0)
        }
    };
}


public class Fish
{
    private int _timer;

    public Fish(int timer)
    {
        _timer = timer;
    }
    
    public Fish() : this(8)
    {
    }

    public Fish NewDay()
    {
        if (_timer == 0)
        {
            _timer = 6;
            return new Fish();
        }
        _timer -= 1;
        return null;
    }
}
    }
}