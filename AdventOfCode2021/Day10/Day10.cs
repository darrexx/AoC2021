using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AdventOfCode2021.Day10
{
    public class Day10
    {
        private readonly List<char[]> _input;
        private readonly List<char> _openers = new()
        {
            '(', '[', '{', '<'
        };
        private readonly Dictionary<char, int> _symbolValue = new()
        {
            { ')', 1 },
            { ']', 2 },
            { '}', 3 },
            { '>', 4 },
        };

        public Day10()
        {
            _input = File.ReadAllLines("").Select(x => x.ToCharArray()).ToList();
        }

        public int Part1()
        {
            return _input.Select(GetFirstIllegalChar).Select(GetValueForChar).Sum();
        }

        public long Part2()
        {
            var values = _input.Select(GetMissingChars).Where(x => !string.IsNullOrWhiteSpace(x)).Select(CalculateValue)
                .OrderBy(x => x).ToList();
            return values[values.Count / 2];
        }
        
        private static int GetValueForChar(char arg) =>
            arg switch
            {
                ')' => 3,
                ']' => 57,
                '}' => 1197,
                '>' => 25137,
                '*' => 0,
                _ => throw new ArgumentOutOfRangeException(nameof(arg), arg, null)
            };

        private char GetFirstIllegalChar(char[] input)
        {
            var stack = new Stack<char>();
            foreach (var symbol in input)
            {
                if (_openers.Contains(symbol))
                {
                    stack.Push(AsEnding(symbol));
                    continue;
                }

                if (stack.Pop() != symbol)
                {
                    return symbol;
                }
            }
            return '*';
        }

        private string GetMissingChars(char[] input)
        {
            var stack = new Stack<char>();
            foreach (var symbol in input)
            {
                if (_openers.Contains(symbol))
                {
                    var symbolAsEnding = AsEnding(symbol);
                    stack.Push(symbolAsEnding);
                    continue;
                }

                if (stack.Pop() != symbol)
                {
                    return string.Empty;
                }
            }

            return stack.Aggregate(string.Empty, (acc, current) => acc + current);
        }

        private long CalculateValue(string chars)
        {
            var value = 0L;
            foreach (var symbol in chars)
            {
                value *= 5;
                value += _symbolValue[symbol];
            }

            return value;
        }
        
        private static char AsEnding(char opener) =>
            opener switch
            {
                '(' => ')',
                '[' => ']',
                '<' => '>',
                '{' => '}',
                _ => throw new ArgumentOutOfRangeException(nameof(opener), opener, null)
            };
    }
}