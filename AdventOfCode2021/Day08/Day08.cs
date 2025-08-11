using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AdventOfCode2021.Day08
{
    public class Day08
    {
//Lines > Seperated By | > signals
        private readonly List<List<string[]>> _input;

        public Day08()
        {
            _input = File.ReadAllLines("")
                .Select(x =>
                    x.Split('|').Select(y => y.Split(' ', StringSplitOptions.RemoveEmptyEntries)).ToList()).ToList();
        }

        public int Part1()
        {
            var outputs = _input.SelectMany(y => y[1]);
            return outputs.Count(x => x.Length is 2 or 3 or 4 or 7);
        }

        public int Part2()
        {
            var signalMapWithLine = _input.Select(CalculateMapping);
            return signalMapWithLine.Select(tuple => CalculateNumberFromSignals(tuple.signalMap, tuple.line)).Sum();
        }

        private static int CalculateNumberFromSignals(Dictionary<char, char> signalMap, IReadOnlyList<string[]> line)
        {
            var numbers = line[1];
            var number = string.Join("",
                numbers.Select(x => TranslateSignals(signalMap, x)).Select(GetNumberFromSignals)
                    .Select(x => x.ToString()));
            return int.Parse(number);
        }

        private static List<char> TranslateSignals(Dictionary<char, char> signalMap, string signals)
        {
            return signals.Select(x => signalMap[x]).ToList();
        }

        private static int GetNumberFromSignals(IEnumerable<char> signals)
        {
            var sortedString = new string(signals.OrderBy(x => x).ToArray());
            return sortedString switch
            {
                "abcefg" => 0,
                "cf" => 1,
                "acdeg" => 2,
                "acdfg" => 3,
                "bcdf" => 4,
                "abdfg" => 5,
                "abdefg" => 6,
                "acf" => 7,
                "abcdefg" => 8,
                "abcdfg" => 9,
                _ => throw new ArgumentOutOfRangeException(nameof(signals))
            };
        }

        private static (Dictionary<char, char> signalMap, IReadOnlyList<string[]> line) CalculateMapping(
            IReadOnlyList<string[]> line)
        {
            var signalMap = new Dictionary<char, char>();
            var allMappings = line[0];
            var one = allMappings.First(x => x.Length is 2);
            var seven = allMappings.First(x => x.Length is 3);
            var a = seven.Except(one).First();
            signalMap.Add(a, 'a');

            //intersect between 4, 2,3,5,8
            var numbersWithD = allMappings.Where(x => x.Length is 5 or 7 or 4).ToList();
            var d = numbersWithD.Skip(1).Aggregate(new HashSet<char>(numbersWithD.First()),
                (set, current) =>
                {
                    set.IntersectWith(current);
                    return set;
                }).First();
            signalMap.Add(d, 'd');

            var four = allMappings.First(x => x.Length is 4);
            var b = four.Except(one).Except(new[] { d }).First();
            signalMap.Add(b, 'b');

            // var five = allMappings.Where(x =>
            //     x.Length is 5 &&
            //     x.Contains(a) && x.Contains(b) && x.Contains(d) &&
            //     !new string(x.OrderBy(c => c).ToArray()).Contains(new string(one.OrderBy(c => c).ToArray()))).First();
            var five = allMappings.First(x => x.Length is 5 &&
                                              x.Contains(a) && x.Contains(b) && x.Contains(d) &&
                                              !new string(x.OrderBy(c => c).ToArray()).Contains(
                                                  new string(one.OrderBy(c => c).ToArray())));
            var g = five.Except(new[] { b, d, a }.Concat(one)).First();
            signalMap.Add(g, 'g');

            var f = five.Except(new[] { a, b, d, g }).First();
            signalMap.Add(f, 'f');

            var c = one.Except(new[] { f }).First();
            signalMap.Add(c, 'c');

            var eight = allMappings.First(x => x.Length is 7);
            var e = eight.Except(new[] { a, b, c, d, f, g }).First();
            signalMap.Add(e, 'e');

            return (signalMap, line);
        }
    }
}