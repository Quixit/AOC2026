var input = (await File.ReadAllTextAsync("../../../input.txt")).Split(Environment.NewLine).Select(int.Parse);

var dictionary = new Dictionary<int, int>();

foreach (var line in input)
{
    if (dictionary.TryGetValue(line, out var value))
        dictionary[line] = value + 1;
    else
        dictionary.Add(line, 1);
}

var sorted = dictionary.OrderByDescending(x => x.Value).Select(x => x.Key);

var results = sorted.Take(3).ToArray();
var aggregated = results.Aggregate((x, y) => x * y);

Console.WriteLine("Top 3 {0}", string.Join(",", results));
Console.WriteLine($"Aggregated {aggregated}");

var leastResults = sorted.TakeLast(3).ToArray();
var leastAggregated = leastResults.Aggregate((x, y) => x * y);

Console.WriteLine("Bottom 3 {0}", string.Join(",", leastResults));
Console.WriteLine($"Aggregated {leastAggregated}");
