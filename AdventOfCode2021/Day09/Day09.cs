using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AdventOfCode2021.Day09
{
    public class Day09
    {
        private readonly int[,] _map;
        private readonly bool[,] _partOfBasinOr9;

        public Day09()
        {
            var input = File.ReadAllLines("");
            var xLength = input.First().Length;
            var yLength = input.Length;
            _map = new int[xLength, yLength];
            _partOfBasinOr9 = new bool[xLength, yLength];
            for (var y = 0; y < input.Length; y++)
            {
                var line = input[y];
                for (var x = 0; x < line.Length; x++)
                {
                    _map[x, y] = int.Parse(line[x].ToString());
                }
            }
        }

        public int Part1()
        {
            var sum = 0;
            for (var x = 0; x < _map.GetLength(0); x++)
            {
                for (var y = 0; y < _map.GetLength(1); y++)
                {
                    if (IsLowPoint(x, y))
                    {
                        sum += _map[x, y] + 1;
                    }
                }
            }

            return sum;
        }

        private bool IsLowPoint(int x, int y)
        {
            var isLow = true;
            if (x != 0)
            {
                isLow &= _map[x, y] < _map[x - 1, y];
            }

            if (x != _map.GetLength(0) - 1)
            {
                isLow &= _map[x, y] < _map[x + 1, y];
            }

            if (y != 0)
            {
                isLow &= _map[x, y] < _map[x, y - 1];
            }

            if (y != _map.GetLength(1) - 1)
            {
                isLow &= _map[x, y] < _map[x, y + 1];
            }

            return isLow;
        }
        //https://en.wikipedia.org/wiki/Flood_fill
        //https://www.techiedelight.com/flood-fill-algorithm/
        public int Part2()
        {
            var basinSizes = new List<int>();
            for (var x = 0; x < _map.GetLength(0); x++)
            {
                for (var y = 0; y < _map.GetLength(1); y++)
                {
                    if (_partOfBasinOr9[x, y])
                        continue;

                    basinSizes.Add(CreateBasins(x, y));

                }
            }

            return basinSizes.OrderByDescending(x => x).Take(3)
                .Aggregate((multiplied, current) => multiplied * current);
        }

        private int CreateBasins(int x, int y)
        {
            if (_partOfBasinOr9[x, y])
            {
                return 0;
            }

            _partOfBasinOr9[x, y] = true;
            if (_map[x, y] == 9)
            {
                return 0;
            }

            var count = 0;
            if (x != 0)
            {
                count += CreateBasins(x - 1, y);
            }

            if (x != _map.GetLength(0) - 1)
            {
                count += CreateBasins(x + 1, y);
            }

            if (y != 0)
            {
                count += CreateBasins(x, y - 1);
            }

            if (y != _map.GetLength(1) - 1)
            {
                count += CreateBasins(x, y + 1);
            }

            return count + 1;
        }
    }
}