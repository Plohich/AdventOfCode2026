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
    }
}