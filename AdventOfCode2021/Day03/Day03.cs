using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace AdventOfCode2021.Day03
{
    public class Day03
    {
        private readonly ILookup<int, int> _input;
        private readonly int _lines;
        private readonly string[] _input2;

        public Day03()
        {
            var lines = File.ReadAllLines(
                "");
            var lineLength = lines.First().Length;
            _lines = lines.Length;
            _input = string.Join(string.Empty, lines).Select((x, i) => (int.Parse(x.ToString()), i))
                .ToLookup(tuple => tuple.i % lineLength, tuple => tuple.Item1);
            _input2 = File.ReadAllLines(
                "");
        }

        public int Part1()
        {
            var gamma = new StringBuilder();
            var epsilon = new StringBuilder();
            foreach (var key in _input.Select(x => x.Key).OrderBy(x => x))
            {
                if (_input[key].Sum() > _lines / 2)
                {
                    gamma.Append('1');
                    epsilon.Append('0');
                }
                else
                {
                    gamma.Append('0');
                    epsilon.Append('1');
                }
            }

            var gammaValue = Convert.ToInt32(gamma.ToString(), 2);
            var epsilonValue = Convert.ToInt32(epsilon.ToString(), 2);
            return gammaValue * epsilonValue;
        }

        public int Part2()
        {
            var oxygen = CalculateRating(_input2, true);
            var co2 = CalculateRating(_input2, false);

            var oxygenValue = Convert.ToInt32(oxygen, 2);
            var co2Value = Convert.ToInt32(co2, 2);
            return oxygenValue * co2Value;
        }

        private static string CalculateRating(IEnumerable<string> lines, bool isOxygen, int index = 0)
        {
            var linesList = lines.ToList();
            if (linesList.Count == 1)
            {
                return linesList.First();
            }

            var indexBits = linesList.Select(x => int.Parse(x[index].ToString()));
            int relevantBitValue;
            if (isOxygen)
            {
                relevantBitValue = indexBits.Sum() >= Math.Ceiling((double)linesList.Count / 2) ? 1 : 0;
            }
            else
            {
                relevantBitValue = indexBits.Sum() >= Math.Ceiling((double)linesList.Count / 2) ? 0 : 1;
            }

            linesList.RemoveAll(x => x[index] != relevantBitValue.ToString()[0]);

            return CalculateRating(linesList, isOxygen, index + 1);
        }
    }
}