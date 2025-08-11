using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AdventOfCode2021.Day13
{
    public class Day13
    {
        private readonly bool[,] _grid;
        private readonly List<(FoldBy FoldBy, int Point)> _folds;
    
        public Day13()
        {
            var input = File.ReadAllLines("");
            _folds = input.TakeLast(input.Count(x => x.Contains("fold")))
                .Select(x => x.Split(new[] { "fold along ", "=" }, StringSplitOptions.RemoveEmptyEntries))
                .Select(x => (FoldBy: ToFoldBy(x[0]), Point: int.Parse(x[1]))).ToList();
            var points = input.SkipLast(_folds.Count + 1)
                .Select(x => x.Split(",", StringSplitOptions.RemoveEmptyEntries))
                .Select(points => (X: int.Parse(points[0]), Y: int.Parse(points[1])));
    
    
            _grid = new bool[_folds.Where(x => x.FoldBy == FoldBy.X).Max(x => x.Point) * 2 + 1,
                _folds.Where(x => x.FoldBy == FoldBy.Y).Max(x => x.Point) * 2 + 1];
            foreach (var (x, y)  in points)
            {
                _grid[x,y] = true;
            }
            
        }
    
        public int Part1()
        {
            Fold(_folds.Take(1));
    
            return _grid.Cast<bool>().Count(x => x);
        }
    
        public void Part2()
        {
            Fold(_folds);
    
            var lowestXFold = _folds.Where(x => x.FoldBy == FoldBy.X).Min(x => x.Point);
            var lowestYFold = _folds.Where(x => x.FoldBy == FoldBy.Y).Min(x => x.Point);
    
            for (var x = 0; x < lowestXFold+3; x++)
            {
                for (var y = 0; y < lowestYFold+3; y++)
                {
                    Console.Write(_grid[x,y] ? "#" : " ");
                }
                Console.WriteLine();
            }
        }
    
    
        private void Fold(IEnumerable<(FoldBy FoldBy, int Point)> folds)
        {
            foreach (var (foldBy, point) in folds)
            {
                switch (foldBy)
                {
                    case FoldBy.X:
                    {
                        for (var x = point+1; x < _grid.GetLength(0); x++)
                        {
                            for (var y = 0; y < _grid.GetLength(1); y++)
                            {
                                if (!_grid[x, y]) continue;
                                _grid[point - (x - point), y] = true;
                                _grid[x, y] = false;
                            }
                        }
                        break;
                    }
                    case FoldBy.Y:
                    {
                        for (var x = 0; x < _grid.GetLength(0); x++)
                        {
                            for (var y = point; y < _grid.GetLength(1); y++)
                            {
                                if (!_grid[x, y]) continue;
                                _grid[x, point - (y - point)] = true;
                                _grid[x, y] = false;
                            }
                        }
                        break;
                    }
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }
        
        private static FoldBy ToFoldBy(string s) =>
            s switch
            {
                "y" => FoldBy.Y,
                "x" => FoldBy.X,
                _ => throw new ArgumentOutOfRangeException(nameof(s), s, null)
            };
    
        private enum FoldBy
        {
            X,Y
        }
    }
}