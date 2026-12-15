var input = (await File.ReadAllTextAsync("../../../input.txt")).Split(Environment.NewLine).Select(int.Parse);

var dictionary = new Dictionary<int, int>();

foreach (var line in input)
{
    if (dictionary.TryGetValue(line, out var value))
        dictionary[line] = value + 1;
    else
        dictionary.Add(line, 1);
}

var results = dictionary.OrderByDescending(x => x.Value).Select(x => x.Key).Take(3);
var aggregated = results.Aggregate((x, y) => x * y);

Console.WriteLine("Top 3 {0}", string.Join(",", results));
Console.WriteLine($"Aggregated {aggregated}");