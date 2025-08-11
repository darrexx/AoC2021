using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AdventOfCode2021.Day05
{
    public class Day05
    {
        private readonly List<(int x1, int y1, int x2, int y2)> _lines;

        public Day05()
        {
            var input = File.ReadAllLines(
                "");
            _lines = input.Select(x => x.Split(new[] { ' ', '-', '>', ',' }, StringSplitOptions.RemoveEmptyEntries))
                .Select(x => (x1: int.Parse(x[0]), y1: int.Parse(x[1]), x2: int.Parse(x[2]), y2: int.Parse(x[3])))
                .ToList();
        }

        public int Part1()
        {
            var horizontal = _lines.Where(line => line.x1 == line.x2);
            var vertical = _lines.Where(line => line.y1 == line.y2);
            var dict = new Dictionary<(int x, int y), int>();
            foreach (var (x1, y1, _, y2) in horizontal)
            {
                var y1IsLarger = y1 > y2;
                for (var i = y1IsLarger ? y2 : y1; i <= (y1IsLarger ? y1 : y2); i++)
                {
                    dict[(x1, i)] = dict.GetValueOrDefault((x1, i)) + 1;
                }
            }

            foreach (var (x1, y1, x2, _) in vertical)
            {
                var x1IsLarger = x1 > x2;
                for (var i = x1IsLarger ? x2 : x1; i <= (x1IsLarger ? x1 : x2); i++)
                {
                    dict[(i, y1)] = dict.GetValueOrDefault((i, y1)) + 1;
                }
            }

            return dict.Values.Count(x => x >= 2);
        }

        public int Part1New()
        {
            var dict = new Dictionary<(int x, int y), int>();

            foreach (var (x1, y1, x2, y2) in _lines)
            {
                if (x1 == x2 || y1 == y2) continue;
                var xDirection = Math.Sign(x2 - x1);
                var yDirection = Math.Sign(y2 - y1);
                for (int x = x1, y = y1;
                    x != x2 + xDirection || y != y2 + yDirection;
                    x += xDirection, y += yDirection)
                {
                    dict[(x, y)] = dict.GetValueOrDefault((x, y)) + 1;
                }
            }

            return dict.Values.Count(x => x >= 2);
        }

        public int Part2()
        {
            var dict = new Dictionary<(int x, int y), int>();

            foreach (var (x1, y1, x2, y2) in _lines)
            {
                var xDirection = Math.Sign(x2 - x1);
                var yDirection = Math.Sign(y2 - y1);
                for (int x = x1, y = y1;
                    x != x2 + xDirection || y != y2 + yDirection;
                    x += xDirection, y += yDirection)
                {
                    dict[(x, y)] = dict.GetValueOrDefault((x, y)) + 1;
                }
            }

            return dict.Values.Count(x => x >= 2);
        }
    }
}