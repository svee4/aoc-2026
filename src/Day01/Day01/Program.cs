
using System.Runtime.InteropServices;

var map = new Dictionary<int, int>();

foreach (var line in File.ReadAllLines("input.txt"))
{
    var id = int.Parse(line);
    ref var occurences = ref CollectionsMarshal.GetValueRefOrAddDefault(map, id, out _);
    occurences++;
}

Console.WriteLine("Part 1: " + map
    .OrderByDescending(kvp => kvp.Value)
    .Take(3)
    .Select(kvp => kvp.Key)
    .Aggregate(1, (l, r) => l * r));

Console.WriteLine("Part 2: " + map
    .OrderByDescending(kvp => kvp.Value)
    .Reverse()
    .Take(3)
    .Select(kvp => kvp.Key)
    .Aggregate(1, (l, r) => l * r));