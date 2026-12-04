using System.Runtime.CompilerServices;

Main();
static void Main()
{
    int part = 1;
    if (part != 2)
    {
        Console.Write("Part1: ");
        Part1();
    }
    if (part != 1)
    {
        Console.Write("Part2: ");
        Part2();
    }
}

static void Part1()
{
    var f = File.ReadAllLines("../../../data.txt");
    int total = 0;

    foreach (var targetCode in f)
    {
        List<char> currentCode = new List<char>();
        bool done = false;
        int currentLocation = 0;
        while (currentLocation != -1)
        {
            if (targetCode[currentLocation] != '?')
            {
                currentCode.Add(targetCode[currentLocation]);
            }
            currentLocation = IsDone(targetCode, currentCode);
        }

        total += currentCode.Count();
    }
    
    Console.WriteLine(total);
}

static int IsDone(string targetCode, List<char> currentCode)
{
    for (int i = 0; i < targetCode.Length; i++)
    {
        if (targetCode[i] != '?' && targetCode[i] != currentCode[i % currentCode.Count])
        {
            return i;
        }
    }

    return -1;
}

static void Part2(){}