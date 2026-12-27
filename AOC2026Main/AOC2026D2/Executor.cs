namespace AOC2026Main.AOC2026D2;

public static class Executor
{
    public static void ExecuteP1(string pathToInput)
    {
        try
        {
            int accumulator = 0;
            int currentWayPointIdx = 0;
            var robotPathSequence = "roygbv".AsSpan();
            string inputFilePath = Path.Combine(pathToInput, "AOC2026-02.dat");
            var robotProgram = File.ReadAllText(inputFilePath).AsSpan();
            for (int i = 0; i < robotProgram.Length; i++)
            {
                accumulator += (robotPathSequence.IndexOf(robotProgram[i]), currentWayPointIdx) switch
                {
                    var (x, y) when x > y => x - y,
                    var (x, y) when x < y => 6 - y + x,
                    _ => 6
                };

                currentWayPointIdx = robotPathSequence.IndexOf(robotProgram[i]);
            }


            Console.WriteLine($"Total distance travelled by Robot: {accumulator}");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    public static void ExecuteP2(string pathToInput)
    {
        try
        {
            char currentWayPoint = 'r';
            int distanceAccum = 0;
            var robotPathSequence = "roygbv".ToCharArray();
            string inputFilePath = Path.Combine(pathToInput, "AOC2026-02.dat");
            var robotProgram = File.ReadAllText(inputFilePath)
                .ToCharArray()
                .CountBy(symb => symb)
                .ToDictionary();

            while (robotProgram.Keys.Any())
            {
                if (robotProgram.TryGetValue(currentWayPoint, out var value))
                {
                    distanceAccum += value * 6;
                    robotProgram.Remove(currentWayPoint);
                }
                else
                {
                    int maxDistance;
                    (currentWayPoint, maxDistance) = CalculateNextWayPoint(currentWayPoint, robotProgram.Keys);
                    robotProgram[currentWayPoint]--;
                    distanceAccum += maxDistance;
                    
                    if (robotProgram[currentWayPoint] == 0)
                    {
                        robotProgram.Remove(currentWayPoint);
                    }
                }
            }

            Console.WriteLine($"Total max distance that will be travelled by Robot: {distanceAccum}");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    private static (char, int) CalculateNextWayPoint(char currentWayPoint, IReadOnlyCollection<char> pointsToVisit)
    {
        int maxDistance = 0;
        char farthestWayPoint = ' ';
        for (int i = 0; i < pointsToVisit.Count; i++)
        {
            int distance = ("roygbv".IndexOf(currentWayPoint), "roygbv".IndexOf(pointsToVisit.ElementAt(i))) switch
            {
                var (x, y) when x < y => y - x,
                var (x, y) when x > y => 6 - x + y,
                _ => 6
            };
            if (distance > maxDistance)
            {
                maxDistance = distance;
                farthestWayPoint = pointsToVisit.ElementAt(i);
                
            }
        }
        return (farthestWayPoint, maxDistance);
    }

}
