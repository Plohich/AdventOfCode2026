namespace AOC2026Main.AOC2026D1;

public static class Executor
{
    public static void Execute(string pathToInput)
    {
        try
        {
            string inputFilePath = Path.Combine(pathToInput, "AOC2026-01.dat");
            var  idsProduct = File.ReadAllLines(inputFilePath)
                .Select(item => (int.Parse(item)))
                .CountBy(item => item)
                // Order by Desc for first requirement
                .OrderBy(item => item.Value)
                .Take(3)    
                .Select(item => item.Key)
                .Aggregate((acc, next) => acc * next);

            
            Console.WriteLine($"Product of the three most occuring IDS: {idsProduct}");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
}