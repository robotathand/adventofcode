main();
static void main()
{
    int part = 2;
    if (part != 2)
    {
        Console.WriteLine("Part1: ");
        part1();
    }
    if (part != 1)
    {
        Console.WriteLine("Part2: ");
        part2();
    }
}

static void part1()
{
    var f = File.ReadAllLines("../../../data.txt");
    int size = f.Length;
    char[,] map = MapFile(f);
    int total = 0;
    
    for (int r = size - 2; r >= 0; r--)
    {
        for (int c = size - 2; c >= 0; c--)
        {
            if (map[r, c] != '#'){continue;}
            int largestDimension = r > c ? r : c;

            for (int i = 1; i < size - largestDimension; i++)
            {
                if (
                    map[r, c + i] == '#'
                    && map[r + i, c] == '#'
                    && map[r + i, c + i] == '#'
                )
                {
                    total++;
                    // Console.WriteLine($"r {r}, c {c}, i {i}");
                }
            }
        }
    }
    Console.WriteLine(total);
}

static void part2()
{
    var f = File.ReadAllLines("../../../data.txt");
    int size = f.Length;
    char[,] map = MapFile(f);
    int total = 0;
    
    for (int r = size - 2; r >= 0; r--)
    {
        for (int c = size - 2; c >= 0; c--)
        {
            if (map[r, c] != '#'){continue;}

            for (int r2 = 1; r2 < size - r; r2++)
            {
                for (int c2 = 1; c2 < size - c; c2++)
                {
                    try
                    {
                        if (
                            map[r + r2, c + c2] == '#'
                            && map[r - c2, c + r2] == '#'
                            && map[r + r2 - c2, c + r2 + c2] == '#'
                        )
                        {
                            total++;
                            // Console.WriteLine($"r {r}, c {c}, i {i}");
                        }
                    }
                    catch{}
                }
            }
        }
    }
    Console.WriteLine(total);
}

static char[,] MapFile(string[] f)
{
    char[,] map = new char[f.Length, f[0].Length];
    for (int r = f.Length - 1; r >= 0; r--)
    {
        for (int c = f[0].Length -1 ; c >= 0; c--)
        {
            map[r, c] = f[r][c];
        }
    }

    return map;
}