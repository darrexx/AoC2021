using System;
using System.IO;
using System.Linq;

namespace AdventOfCode2021.Day02
{
    public class Day02
    {
        private readonly (Direction direction, int amount)[] _input;
        
        private enum Direction
        {
            Forward,
            Down,
            Up
            
        }
        
        public Day02()
        {
            _input = File.ReadAllLines("")
                .Select(x => x.Split(' ', StringSplitOptions.TrimEntries))
                .Select(x => (Enum.Parse<Direction>(x[0], true), int.Parse(x[1]))).ToArray();
        }

        public int Part1()
        {
            var x = _input.Sum(tuple => tuple.direction == Direction.Forward ? tuple.amount : 0);
            var y = _input.Sum(tuple =>
                tuple.direction switch
                {
                    Direction.Down => tuple.amount,
                    Direction.Up => -tuple.amount,
                    Direction.Forward => 0,
                    _ => 0
                });
            return x * y;
        }
        
        public int Part2()
        {
            var x = _input.Sum(tuple => tuple.direction == Direction.Forward ? tuple.amount : 0);
            var y = _input.Aggregate((sum: 0, aim: 0), (carried, current) =>
            {
                var (sum, aim) = carried;
                var (direction, amount) = current;
                return direction switch
                {
                    Direction.Down => (sum, aim + amount),
                    Direction.Up => (sum, aim - amount),
                    Direction.Forward => (sum + (aim * amount), aim),
                    _ => throw new ArgumentOutOfRangeException()
                };
            }).sum;
            return x * y;
        }
    }
}