using FSWeatherMonitor.ConsoleApp;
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
    { AppState.FetchData, "Fetch Data from API" },
    { AppState.ViewStats, "View Statistics" },
    { AppState.Exit, "Exit Program" },
};

var layout = UI.BuildLayout();


AnsiConsole.Live(layout)
    .Start(ctx =>
    {
        int current = 0;
        string content = "";
        Panel panel;

        do
        {
            if (state == AppState.MainMenu)
            {
                panel = UI.BuildMenuPanel(mainMenuOptions, current);
            }
            else
            {
                panel = UI.PanelBuilder(new Markup(content), 80, 25);
            }

            layout["Center"].Update(panel);

            ctx.Refresh();


            ConsoleKeyInfo keypress;
            keypress = Console.ReadKey(true);

            if (state == AppState.Report)
            {
                state = AppState.MainMenu;
                continue;
            }

            if (state == AppState.MainMenu)
            {

                if (keypress.Key == ConsoleKey.Enter)
                {
                    state = mainMenuOptions.ElementAt(current).Key;
                }
                else
                    current = InputHandler.HandleMenuInput(keypress, mainMenuOptions.Count, current);
            }

            if (state == AppState.Exit)
            {
                Console.Clear();
                Environment.Exit(0);
            }
            else if (state == AppState.ImportData)
            {
                var dataImporter = new CSVDataImporter(_db);
                var (results, errors) = dataImporter.ImportFromFileCSV("Data\\weather_data.csv");

                content = "";
                foreach (var result in results)
                {
                    content += $"[Yellow]{result}[/]\n";
                }

                state = AppState.Report;
            }

        }
        while (true);

    });

