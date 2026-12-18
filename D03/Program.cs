var input = (await File.ReadAllTextAsync("../../../input.txt")).Split(Environment.NewLine);

// Assume that every X we find might be the top left X any number of squares until the map width is exceeded.

var count = 0;

for (var y = 0; y < input.Length; y++)
{
    for (var x = 0; x < input.Length; x++)
    {
        if (input[y][x] == '#')
        { 
            //Check every square this could be the top left X in.
            for (var i = 1; i < input.Length; i++)
            {
                if (y + i >= input.Length || x + i >= input[0].Length)
                    break;
                
                if (input[y + i][x] == '#' && input[y][x + i] == '#' && input[y + i][x + i] == '#')
                {
                    count++; 
                }
            }
        }
    }
}

Console.WriteLine($"There are {count} squares.");