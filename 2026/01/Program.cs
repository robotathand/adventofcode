main();
static void main()
{
    int part = 2;
    if (part != 2)
    {
        part1();
    }
    if (part != 1)
    {
        part2();
    }
}

static void part1()
{
    var lines = File.ReadAllLines("./data.txt");
    Dictionary<int, int> boxes = new Dictionary<int, int>();

    foreach (string line in lines)
    {
        int lineInt = Int32.Parse(line);
        if (!boxes.ContainsKey(lineInt))
        {
            boxes.Add(lineInt, 1);
        }
        else
        {
            boxes[lineInt]++;
        }
    }

    int[] maxKeys = new int[3];
    int[] maxValues = new int[3];

    foreach (KeyValuePair<int, int> box in boxes)
    {
        if (box.Value > maxValues.Min())
        {
            int location = maxValues.IndexOf(maxValues.Min());
            maxKeys[location] = box.Key;
            maxValues[location] = box.Value;
        }
    }
    
    Console.WriteLine(maxKeys[0] * maxKeys[1] * maxKeys[2]);
}

static void part2()
{
    var lines2 = File.ReadAllLines("./data.txt");
    Dictionary<int, int> boxes2 = new Dictionary<int, int>();

    foreach (string line2 in lines2)
    {
        int lineInt2 = Int32.Parse(line2);
        if (!boxes2.ContainsKey(lineInt2))
        {
            boxes2.Add(lineInt2, 1);
        }
        else
        {
            boxes2[lineInt2]++;
        }
    }

    int[] minKeys = new int[3];
    int[] minValues = {10000, 10000, 10000};

    foreach (KeyValuePair<int, int> box in boxes2)
    {
        if (box.Value < minValues.Max())
        {
            int location2 = minValues.IndexOf(minValues.Max());
            minKeys[location2] = box.Key;
            minValues[location2] = box.Value;
        }
    }
    
    Console.WriteLine(minKeys[0] * minKeys[1] * minKeys[2]);
}