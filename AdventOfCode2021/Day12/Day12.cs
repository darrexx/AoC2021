using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AdventOfCode2021.Day12
{
    public class Day12
    {
        private readonly ILookup<string, string> _adjacentList;

        public Day12()
        {
            _adjacentList = File.ReadAllLines("")
                .Select(x => x.Split("-", StringSplitOptions.RemoveEmptyEntries))
                .SelectMany(x => new[] { (Start: x[0],End: x[1]), (Start:x[1], End: x[0]) }).ToLookup(x => x.Start, x => x.End);
        }

        public int Part1()
        {
            var visited = new List<string>();
            visited.Add("start");
            var currentPath = new List<string>();
            
            currentPath.Add("start");

            var paths = new List<string>();
            FindPath("start", "end", visited, currentPath, paths);
            return paths.Select(x => x.ToCharArray()).Count(x => x.Any(char.IsLower));
        }

        public int Part2()
        {
            var visited = new List<string>();
            visited.Add("start");
            var currentPath = new List<string>();
            
            currentPath.Add("start");

            var paths = new List<string>();
            FindPath2("start", "end", visited, currentPath, paths);
            return paths.Count;
        }

        private void FindPath(string current, string end, ICollection<string> visited, ICollection<string> currentPath, ICollection<string> foundPaths)
        {

            if (current == end)
            {
                foundPaths.Add(string.Join(" ", currentPath));
                return;
            }

            if(current.Any(char.IsLower))
            {
                visited.Add(current);
            }
            
            foreach (var adjacent in _adjacentList[current])
            {
                if (visited.Contains(adjacent)) continue;
                currentPath.Add(adjacent);
                FindPath(adjacent, end, visited, currentPath, foundPaths);
                currentPath.Remove(adjacent);
            }

            visited.Remove(current);
        }
        
        private void FindPath2(string current, string end, ICollection<string> visited, ICollection<string> currentPath, ICollection<string> foundPaths)
        {

            if (current == end)
            {
                foundPaths.Add(string.Join(" ", currentPath));
                return;
            }

            if(current.Any(char.IsLower))
            {
                visited.Add(current);
            }

            foreach (var adjacent in _adjacentList[current])
            {
                if (visited.Count(x => x == adjacent) > 1 || (adjacent.Any(char.IsLower) && visited.Contains(adjacent) && visited.Distinct().Count() < visited.Count - 1)) continue;
                currentPath.Add(adjacent);
                FindPath2(adjacent, end, visited, currentPath, foundPaths);
                currentPath.Remove(adjacent);
            }

            visited.Remove(current);
        }
    }
}