using System;
using System.IO;
using System.Linq;

namespace AdventOfCode2021.Day11
{
    public class Day11
    {
        private readonly int[,] _grid;
        private bool[,] _alreadyFlashed;

        public Day11()
        {
            var input = File.ReadAllLines("");
            _grid = new int[10, 10];
            _alreadyFlashed = new bool[10, 10];
            for (var y = 0; y < 10; y++)
            {
                var line = input[y];
                for (var x = 0; x < 10; x++)
                {
                    _grid[x, y] = int.Parse(line[x].ToString());
                }
            }
        }

        public int Part1()
        {
            var flashCount = 0;
            foreach (var _ in Enumerable.Range(1, 100))
            {
                for (var x = 0; x < _grid.GetLength(0); x++)
                {
                    for (var y = 0; y < _grid.GetLength(1); y++)
                    {
                        TriggerIncrease(x, y);
                    }
                }

                for (var x = 0; x < _grid.GetLength(0); x++)
                {
                    for (var y = 0; y < _grid.GetLength(1); y++)
                    {
                        if (!_alreadyFlashed[x, y]) continue;
                        flashCount += 1;
                        _alreadyFlashed[x, y] = false;
                        _grid[x, y] = 0;
                    }
                }
            }

            return flashCount;
        }

        private void TriggerIncrease(int x, int y)
        {
            if (_alreadyFlashed[x, y])
            {
                return;
            }

            _grid[x, y] += 1;

            if (_grid[x, y] < 10)
            {
                return;
            }

            _alreadyFlashed[x, y] = true;
            for (var x1 = x - 1; x1 <= x + 1; x1++)
            {
                for (var y1 = y - 1; y1 <= y + 1; y1++)
                {
                    if (x1 >= 0 && x1 < _grid.GetLength(0) && y1 >= 0 && y1 < _grid.GetLength(1))
                    {
                        TriggerIncrease(x1, y1);
                    }
                }
            }
        }

        public int Part2()
        {
            var step = 0;
            while (true)
            {
                step += 1;
                for (var x = 0; x < _grid.GetLength(0); x++)
                {
                    for (var y = 0; y < _grid.GetLength(1); y++)
                    {
                        TriggerIncrease(x, y);
                    }
                }

                if (_alreadyFlashed.Cast<bool>().All(x => x))
                    return step;

                for (var x = 0; x < _grid.GetLength(0); x++)
                {
                    for (var y = 0; y < _grid.GetLength(1); y++)
                    {
                        if (!_alreadyFlashed[x, y]) continue;
                        _alreadyFlashed[x, y] = false;
                        _grid[x, y] = 0;
                    }
                }
            }
        }
    }
}