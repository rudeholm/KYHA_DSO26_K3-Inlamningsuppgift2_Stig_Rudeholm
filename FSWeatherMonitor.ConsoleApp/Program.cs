using FSWeatherMonitor.ConsoleApp;
using FSWeatherMonitor.Core;
using FSWeatherMonitor.Core.Constants;
using FSWeatherMonitor.Data;
using FSWeatherMonitor.Data.Models;
using Microsoft.Data.SqlClient;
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
    { AppState.FetchWeatherData, "Fetch Weather from API" },
    { AppState.ViewStats, "View Statistics" },
    { AppState.Exit, "Exit Program" },
};

var layout = UI.BuildLayout();
var appLogo = new AppLogo();

await AnsiConsole.Live(layout)
    .StartAsync(async ctx =>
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

            layout["Top"].Update(
                new Panel(
                    new Padder(
                        Align.Center(
                            new Rows(
                                new Markup(
                                    appLogo.ToMarkupString()
                                ),
                                new Markup(
                                    $"[{Palette.Blue}]Weather Monitor[/]"
                                )
                            )
                        ),
                        new Padding(0, 2, 0, 0)
                    )
                ).NoBorder()
            );

            layout["Middle"].Update(panel);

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
                var (results, errors) = dataImporter.ImportFromFileCSV("weather_data.csv");

                content = "";
                foreach (var result in results)
                {
                    content += $"[Yellow]{result}[/]\n";
                }

                state = AppState.Report;
            }
            else if (state == AppState.FetchWeatherData)
            {
                CurrentWeather? currentWeather = null;

                content = "";
                var weatherService = new WeatherService();
                try
                {
                    currentWeather = await weatherService.GetGavleWeatherAsync();
                }
                catch (Exception ex)
                {
                    content += "Error - Fetching API data failed.\n";
                    content += ex.Message;
                }
                if (currentWeather is not null)
                {
                    content += "Current weather in Gävle / Sweden:\n";
                    content += $"Temperature: {currentWeather!.Temperature:F2} °C\n";
                    content += $"Relative Humidity: {currentWeather!.Humidity:F2} %\n";
                    content += $"Time: {currentWeather!.Timestamp}\n";

                    var weatherDataPoint = currentWeather.ToWeatherDataPoint("Gavle_OpenMeteo");

                    try
                    {
                        _db.WeatherDataPoints.Add(weatherDataPoint);
                        _db.SaveChanges();
                        content += "Data point added to database.";
                    }
                    catch (DbUpdateException)
                    {
                        content += "(Data point already exists in database.)";
                    }
                    catch (Exception ex)
                    {
                        content += "Error - Datapoint could not be saved to database:\n";
                        content += ex.Message;
                    }
                }
                state = AppState.Report;
            }
            else if (state == AppState.ViewStats)
            {

            }

        }
        while (true);

    });
