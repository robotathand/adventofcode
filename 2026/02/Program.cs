main();
static void main()
{
    int part = 0;
    if (part != 2)
    {
        Console.Write("Part1: ");
        part1();
    }
    if (part != 1)
    {
        Console.Write("Part2: ");
        part2();
    }
}

static void part1()
{
    string f = File.ReadAllText("./data.txt");
    string order = "roygbv";
    int total = 0;
    int currentLocation;
    int lastLocation = 0;

    foreach (char waypoint in f)
    {
        currentLocation = order.IndexOf(waypoint);
        total += (currentLocation > lastLocation)
            ? (currentLocation - lastLocation)
            : (currentLocation - lastLocation + 6);
        lastLocation = currentLocation;
    }
    
    Console.WriteLine(total);
}

static void part2()
{
    string f = File.ReadAllText("./data.txt");
    string order = "oygbvr";
    int total = 0;
    int[] orderedF = f.ToCharArray().Select(x => order.IndexOf(x)).ToArray();
    orderedF.Sort();
    Array.Reverse(orderedF);
    int currentLocation;
    int lastLocation = 5;

    foreach (int waypoint in orderedF)
    {
        currentLocation = waypoint;
        total += (currentLocation > lastLocation)
            ? (currentLocation - lastLocation)
            : (currentLocation - lastLocation + 6);
        
        lastLocation = currentLocation;
    }
    
    Console.WriteLine(total);
}