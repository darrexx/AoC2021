using System;
using System.IO;
using System.Linq;

namespace AdventOfCode2021.Day01
{
    public class Day01
    {
        private readonly int[] _input;
        
        public Day01()
        {
            _input = File.ReadAllLines("").Select(int.Parse).ToArray();
        }

        public int Part1New()
        {
            return _input.Zip(_input[1..]).Count(x => x.First < x.Second);
        }

        public int Part1Old()
        {
            return _input.Aggregate((sum: 0, previous: _input.First()),
                (tuple, current) => tuple.previous < current ? (tuple.sum + 1, current): (tuple.sum, current)).sum;
        }
        
        public int Part2()
        {
            return _input.Zip(_input[1..]).Zip(_input[2..]).Zip(_input[3..]).Count(x =>
                x.First.First.First + x.First.First.Second + x.First.Second <
                +x.First.First.Second + x.First.Second + x.Second);
        }

        public int Part2Alt()
        {
            return _input.Zip(_input[3..]).Count(x => x.First < x.Second);
        }
    }
}