using Microsoft.Extensions.Configuration;

namespace AOC2026Main;

class Program
{
    static void Main(string[] args)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .Build();
        string? pathToInput = configuration["InputDataDirectory"];
        //AOC2026D1.Executor.Execute(pathToInput!);
        //AOC2026D2.Executor.ExecuteP1(pathToInput!);
        AOC2026D2.Executor.ExecuteP2(pathToInput!);
    }
}