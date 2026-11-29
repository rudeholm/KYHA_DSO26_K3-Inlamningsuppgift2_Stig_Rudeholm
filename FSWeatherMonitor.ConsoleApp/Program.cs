using FSWeatherMonitor.Core.Constants;
using FSWeatherMonitor.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Spectre.Console;

var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: true)
    .AddUserSecrets<Program>()
    .Build();

var options = new DbContextOptionsBuilder<FSWeatherMonitorDbContext>()
    .UseSqlServer(config.GetConnectionString("DefaultConnection"))
    .Options;

using var _db = new FSWeatherMonitorDbContext(options);


var state = AppState.MainMenu;

var mainMenuOptions = new Dictionary<AppState, string>(){
    { AppState.ImportData, "Import Data" },
    { AppState.FetchData, "Fetch Data" },
    { AppState.ViewStats, "View Statistics" },
    { AppState.ViewLog, "View Log" },
    { AppState.Exit, "Exit Program" },
};


var layout = new Layout("Root");
layout.SplitColumns(
        new Layout("Left"),
        new Layout("Center").Size(100),
        new Layout("Right")
    );
layout["Left"].Update(new Panel("").NoBorder());
layout["Right"].Update(new Panel("").NoBorder());


AnsiConsole.Live(layout)
    .Start(ctx =>
    {
        var current = 0;

        do
        {
            var menuString = BuildMenuString(mainMenuOptions, current);

            var panel = new Panel(
                Align.Center(
                    new Panel(
                        new Padder(
                            new Markup(menuString),
                            new Padding(4, 2)
                        )
                    )
                    { Width = 40, Height = 12 }
                    .NoBorder()
                )
            ).NoBorder();

            layout["Center"].Update(panel);

            ctx.Refresh();

            ConsoleKeyInfo keypress;
            keypress = Console.ReadKey(true);

            if (keypress.Key == ConsoleKey.Enter)
            {
                state = mainMenuOptions.ElementAt(current).Key;
                break;
            }
            else
                current = HandleMenuInput(keypress, mainMenuOptions.Count, current);

        }
        while (true);
        
    });

if (state == AppState.Exit)
    Environment.Exit(0);
else if (state == AppState.ImportData)
{
    var dataImporter = new CSVDataImporter(_db);
    var (results, errors) = dataImporter.ImportFromFileCSV("Data\\weather_data.csv");

    foreach (var er in errors)
    {
        Console.WriteLine(er);
    }

    foreach (var result in results)
    {
        Console.WriteLine(result);
    }
}

string BuildMenuString(Dictionary<AppState, string> mainMenuOptions, int current, char cursor = '\u27A4')
{
    var menuString = "";
    for (int i = 0; i < mainMenuOptions.Count; i++)
    {
        if (i == current)
            menuString += $"[White]{cursor}  {mainMenuOptions.ElementAt(i).Value} [/]\n";
        else
            menuString += $"[Green]   {mainMenuOptions.ElementAt(i).Value} [/]\n";
    }
    return menuString;
}

int HandleMenuInput(ConsoleKeyInfo keypress, int limit, int current)
{
    switch (keypress.Key)
    {
        case ConsoleKey.UpArrow:
            current = Math.Max(0, --current);
            break;
        case ConsoleKey.DownArrow:
            current = Math.Min(++current, limit - 1);
            break;
        default:
            break;
    }

    return current;
}
