var sample = "roygbvroygbv";
var costs = new Dictionary<char, Dictionary<char, int>>();

var newKey = "";

for (var x = 0; x < sample.Length / 2; x++)
{
    for (var y = 0; y < sample.Length / 2; y++)
    {
        var search = sample[(x+1)..];
        var distance = search.IndexOf(sample[y]) + 1;
        
        if (!costs.ContainsKey(sample[x]))
            costs.Add(sample[x], new  Dictionary<char, int>());
        
        costs[sample[x]].Add(sample[y], distance);
    }
}

var priorityCosts = new Dictionary<char, List<KeyValuePair<char, int>>>();

foreach (var key in costs.Keys)
{
    priorityCosts.Add(key, costs[key].OrderByDescending(k => k.Value).ToList());
}

var input = (await File.ReadAllTextAsync("../../../input.txt"));

var from = 'r';

long total = 0;

foreach (var to in input)
{
    total += costs[from][to];

    from = to;
}

Console.WriteLine("The total cost is: {0}", total);

var instructionCount = input.GroupBy(i => i).ToDictionary(i => i.Key, i => i.Count());

total = 0;

from = 'r';

while (instructionCount.Any())
{
    var priority = priorityCosts[from];

    foreach (var item in priority)
    {
        if (instructionCount.ContainsKey(item.Key))
        {
            instructionCount[item.Key] --;
            Console.WriteLine(item.Value);
            total += item.Value;
            
            if (instructionCount[item.Key] == 0)
                instructionCount.Remove(item.Key);
            
            from = item.Key;
            
            break;
        }
    }
}

Console.WriteLine("The maximized total cost is: {0}", total);