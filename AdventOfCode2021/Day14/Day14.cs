using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AdventOfCode2021.Day14
{
    public class Day14
    {
        private readonly List<char> _startString;
        private readonly Dictionary<string,string> _rules;

        public Day14()
        {
            var input = File.ReadAllLines("");
            _startString = input.First().ToList();
            _rules = input.Skip(2).Select(x => x.Split(" -> ", StringSplitOptions.RemoveEmptyEntries))
                .ToDictionary(x => x[0], x => x[1]);
        }

        public int Part1()
        {
            var currentString = _startString;
            foreach (var _ in Enumerable.Range(1,10))
            {
                var slidingWindows = _startString.Zip(_startString.Skip(1));
                var charsToAdd = new List<string>();
                foreach (var (first, second) in slidingWindows)
                {
                    charsToAdd.Add(_rules[$"{first}{second}"]);
                }

                var firstIndex = 1;
                foreach (var chars in charsToAdd)
                {
                    currentString.Insert(firstIndex, chars.ToCharArray()[0]);
                    firstIndex += 2;
                }
            }

            var max = currentString.GroupBy(x => x).OrderBy(grouping => grouping.Count()).Last().Count();
            var min = currentString.GroupBy(x => x).OrderBy(grouping => grouping.Count()).First().Count();
            return max - min;
        }

        public ulong Part2()
        {
            var slidingWindow = _startString.Zip(_startString.Skip(1));
            var pairs = new Dictionary<string, ulong>();
            foreach (var (first, second) in slidingWindow)
            {
                pairs[$"{first}{second}"] = pairs.GetValueOrDefault($"{first}{second}")+1;
            }
            foreach (var _ in Enumerable.Range(1,40))
            {
                var newPairs = new Dictionary<string, ulong>();
                foreach (var (key, value) in pairs)
                {
                    var ruleResult = _rules[key];
                    newPairs[$"{key.First()}{ruleResult}"] = newPairs.GetValueOrDefault($"{key.First()}{ruleResult}") + value;
                    newPairs[$"{ruleResult}{key.Last()}"] = newPairs.GetValueOrDefault($"{ruleResult}{key.Last()}") + value;
                }

                pairs = newPairs;
            }

            var charCount = new Dictionary<char, ulong>();
            foreach (var (key, value) in pairs)
            {
                charCount[key[0]] = charCount.GetValueOrDefault(key[0]) + value;
            }
            charCount[_startString[^1]]++;
            var max = charCount.Values.Max();
            var min = charCount.Values.Min();
            
            return max - min;
        }
    }
}