using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AdventOfCode2021.Day04
{
    public class Day04
    {
        private readonly List<int> _numbers;
        private readonly List<Board> _boards;

public Day04()
{
    var lines = File.ReadAllLines(
        "");
    _numbers = lines.First().Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
    var boardLines = lines.Where(x => !string.IsNullOrWhiteSpace(x)).Skip(1).ToList();
    var boards = boardLines.Count / 5;
    var toSkip = 0;
    _boards = new List<Board>(boards);
    while (toSkip < boards)
    {
        _boards.Add(new Board(boardLines.Skip(toSkip * 5).Take(5).ToList()));
        toSkip++;
    }
}

public int Part1()
{
    foreach (var number in _numbers)
    {
        foreach (var board in _boards)
        {
            var sum = board.MarkNumber(number);
            if (sum >= 0)
            {
                return sum;
            }
        }
    }
    return 0;
}

public int Part2()
{
    var wonBoardsSum = 0;
    foreach (var number in _numbers)
    {
        var wonBoardsForNumber = new List<(Board board, int sum)>();
        foreach (var board in _boards)
        {
            var sum = board.MarkNumber(number);
            if (sum >= 0)
            {
                wonBoardsForNumber.Add((board, sum));
            }
        }

        if (wonBoardsForNumber.Count != 0)
        {
            wonBoardsSum = wonBoardsForNumber.First().sum;
        }
        
        foreach (var valueTuple in wonBoardsForNumber)
        {
            _boards.Remove(valueTuple.board);
        }
    }

    return wonBoardsSum;
}

    }

public class Board
{
    private readonly int[,] _entries;
    private readonly bool[,] _marked;

    public Board(IReadOnlyList<string> lines)
    {
        _marked = new bool[5, 5];
        _entries = new int[5, 5];
        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (var j = 0; j < line.Length; j++)
            {
                _entries[index, j] = int.Parse(line[j]);
            } 
        }
    }

    public int MarkNumber(int number)
    {
        for (var i = 0; i < _entries.GetLength(0); i++)
        {
            for (var j = 0; j < _entries.GetLength(1); j++)
            {
                if (_entries[i, j] != number) continue;
                _marked[i, j] = true;
                var sum = CheckForWin(i, j);
                if (sum >= 0)
                {
                    return sum * number;
                }
            }
        }

        return -1;
    }

    private int CheckForWin(int i, int j)
    {
        var win = true;
        for (var row = 0; row < _entries.GetLength(0); row++)
        {
            if (_marked[row, j]) continue;
            win = false;
            break;
        }
        if (win)
        {
            return CalculateUnmarked();
        }

        win = true;
        for (var col = 0; col < _entries.GetLength(1); col++)
        {
            if (_marked[i, col]) continue;
            win = false;
            break;
        }
        if (win)
        {
            return CalculateUnmarked();
        }
        return -1;
    }

    private int CalculateUnmarked()
    {
        var sum = 0;
        for (var i = 0; i < _entries.GetLength(0); i++)
        {
            for (var j = 0; j < _entries.GetLength(1); j++)
            {
                if (!_marked[i, j])
                {
                    sum += _entries[i, j];
                }
            }
        }

        return sum;
    }
}
}