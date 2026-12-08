using FSWeatherMonitor.ConsoleApp;
using FSWeatherMonitor.Core;
using FSWeatherMonitor.Core.Constants;
using FSWeatherMonitor.Data;
using FSWeatherMonitor.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Spectre.Console;
using Spectre.Console.Rendering;
using System.Reflection.Metadata;

var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: true)
    .AddUserSecrets<Program>()
    .Build();

var options = new DbContextOptionsBuilder<FSWeatherMonitorDbContext>()
    .UseSqlServer(config.GetConnectionString("DefaultConnection"))
    .Options;

using var _db = new FSWeatherMonitorDbContext(options);

var mainMenuOptions = new Dictionary<AppState, string>(){
    { AppState.ImportData, "Import Data" },
    { AppState.FetchDataAPI, "Fetch Weather from API" },
    { AppState.SelectStation, "View Statistics" },
    { AppState.Exit, "Exit Program" },
};

var layout = UI.BuildLayout();
var appLogo = new AppLogo();
layout["Top"].Update(
    UI.BuildLogoPanel(appLogo)
);
var appState = AppState.MainMenu;
var option = Option.ShowMainMenu;

IScreen mainMenuScreen = new MainMenuScreen(mainMenuOptions);
var currentScreen = mainMenuScreen;

await AnsiConsole.Live(layout)
    .StartAsync(async ctx =>
    {
        do
        {
            switch (appState)
            {
                case AppState.MainMenu:
                    currentScreen = mainMenuScreen;
                    break;
                case AppState.SelectStation:
                    {
                        if (currentScreen is not SelectStationScreen)
                        {
                            var loadingScreen = new LoadingScreen(new Markup($"[{Palette.Orange}]Loading data from database...[/]"));
                            layout["Middle"].Update(loadingScreen.GetRenderableContent());
                            ctx.Refresh();
                            var weatherStationNames = await FetchWeatherStationNames();
                            currentScreen = new SelectStationScreen([.. weatherStationNames]);
                        }
                    }
                    break;
                case AppState.ViewStats:
                    {
                        string station = ((SelectStationScreen)currentScreen).GetCurrentChoice();
                        currentScreen = new ViewStatisticsScreen(new Markup($"[{Palette.Orange}]{station}[/]"));
                    }
                    break;
                case AppState.ImportData:
                    {
                        var loadingScreen = new LoadingScreen(new Markup($"[{Palette.Orange}]Reading data from file...[/]"));
                        layout["Middle"].Update(loadingScreen.GetRenderableContent());
                        ctx.Refresh();

                        var dataImporter = new CSVDataImporter(_db);
                        var (results, errors) = dataImporter.ImportFromFileCSV("weather_data.csv");

                        string content = "";
                        foreach (var result in results)
                        {
                            content += $"[Yellow]{result}[/]\n";
                        }

                        currentScreen = new ViewReportScreen(new Markup(content));
                    }
                    break;
                case AppState.FetchDataAPI:
                    {
                        CurrentWeather? currentWeather = null;
                        var weatherService = new WeatherService();

                        var loadingScreen = new LoadingScreen(new Markup($"[{Palette.Orange}]Fetching data from API...[/]"));
                        layout["Middle"].Update(loadingScreen.GetRenderableContent());
                        ctx.Refresh();
                        string content = "";
                        try
                        {
                            currentWeather = await weatherService.GetGavleWeatherAsync();
                        }
                        catch (Exception ex)
                        {
                            content += $"[{Palette.Red}]Error - Fetching API data failed.[/]\n";
                            content += ex.Message;
                        }
                        if (currentWeather is not null)
                        {
                            content += $"[{Palette.Yellow}]Current weather in Gävle / Sweden:\n";
                            content += $"Temperature: {currentWeather!.Temperature:F2} °C\n";
                            content += $"Relative Humidity: {currentWeather!.Humidity:F2} %\n";
                            content += $"Time: {currentWeather!.Timestamp}[/]\n";

                            var weatherDataPoint = currentWeather.ToWeatherDataPoint("Gavle_OpenMeteo");

                            try
                            {
                                _db.WeatherDataPoints.Add(weatherDataPoint);
                                await _db.SaveChangesAsync();
                                content += $"[{Palette.Orange}]Data point added to database.[/]";
                            }
                            catch (DbUpdateException)
                            {
                                content += $"[{Palette.Orange}](Data point already exists in database.)[/]";
                                _db.ChangeTracker.Clear();
                            }
                            catch (Exception ex)
                            {
                                content += $"[{Palette.Red}]Error - Datapoint could not be saved to database:\n";
                                content += ex.Message;
                                content += "[/]";
                                _db.ChangeTracker.Clear();
                            }
                        }
                        currentScreen = new ViewReportScreen(new Markup(content));
                    }
                    break;
                case AppState.Exit:
                    if (currentScreen is MainMenuScreen)
                        Environment.Exit(0);
                    else if (currentScreen is ViewStatisticsScreen)
                        appState = AppState.SelectStation;
                    else
                        appState = AppState.MainMenu;
                    continue;
                default:
                    break;
            }

            layout["Middle"].Update(currentScreen.GetRenderableContent());
            layout["Bottom"].Update(UI.BuildBottomPanel(currentScreen.Footer));

            ctx.Refresh();

            ConsoleKeyInfo keypress;
            keypress = Console.ReadKey(true);

            if (keypress.Key == ConsoleKey.Escape)
            {
                appState = AppState.Exit;
                continue;
            }
            else
            {
                appState = currentScreen.HandleInput(keypress, appState);
            }


            continue;

            /*
                        else if (state == AppState.SelectStation)
                        {
                            if (keypress.Key == ConsoleKey.Enter)
                            {
                                var weatherData = _db.WeatherDataPoints
                                    .Select(d => new WeatherDataPoint()
                                    {
                                        StationName = d.StationName,
                                        Timestamp = d.Timestamp,
                                        Temperature = d.Temperature,
                                        Humidity = d.Humidity,
                                        DataSource = d.DataSource
                                    })
                                    .Where(d => d.StationName == "Gavle")
                                    .ToList();
                                content = "";
                                if (weatherData is not null && weatherData.Count > 0)
                                {
                                    content += "Stuff!";
                                }
                                else
                                {
                                    content += "Could not find any weather data for the selected station.";
                                }

                                state = AppState.Report;
                            }
            */
        }
        while (true);

    });

async Task<string[]> FetchWeatherStationNames()
{
    return await _db.WeatherDataPoints
        .Select(d => d.StationName)
        .Distinct()
        .ToArrayAsync();
}

Console.WriteLine(option);

public interface IScreen
{
    public string Footer { get; set; }
    public IRenderable GetRenderableContent();
    public AppState HandleInput(ConsoleKeyInfo keypress, AppState currentAppState);
}

public abstract class InfoScreen(IRenderable content) : IScreen
{
    public IRenderable Content { get; set; } = content;

    public string Footer { get; set; } = string.Empty;

    public virtual IRenderable GetRenderableContent()
        => UI.BuildPanel(Content);

    public virtual AppState HandleInput(ConsoleKeyInfo keypress, AppState currentAppState)
    {
        return currentAppState;
    }
}

public class ViewReportScreen(IRenderable content) : InfoScreen(content), IScreen
{
}

public class ViewStatisticsScreen(IRenderable content) : InfoScreen(content), IScreen
{
}

public class LoadingScreen(IRenderable content) : InfoScreen(content), IScreen
{
}

public abstract class SelectorScreen : IScreen
{
    public List<string> Choices = [];
    public int Current = 0;
    public string Footer { get; set; } =
        $"[{Palette.Gray}][[\u25B2]][[\u25BC]] up/down | [[Enter]] select | [[Esc]] back[/]";

    public virtual IRenderable GetRenderableContent()
    => UI.BuildSelectorPanel([.. Choices], Current);

    public virtual AppState HandleInput(ConsoleKeyInfo keypress, AppState currentAppState)
    {
        switch (keypress.Key)
        {
            case ConsoleKey.UpArrow:
                Current = Math.Max(0, --Current);
                break;
            case ConsoleKey.DownArrow:
                Current = Math.Min(++Current, Choices.Count - 1);
                break;
            default:
                break;
        }

        return currentAppState;
    }
}

public class MainMenuScreen : SelectorScreen, IScreen
{
    Dictionary<AppState, string> MenuOptions = [];

    public MainMenuScreen(Dictionary<AppState, string> menuOptions)
    {
        MenuOptions = menuOptions;
        Choices = [.. menuOptions.Values];
    }

    public override AppState HandleInput(ConsoleKeyInfo keypress, AppState currentAppState)
    {
        if (keypress.Key == ConsoleKey.Enter)
            return MenuOptions.ElementAt(Current).Key;
        return base.HandleInput(keypress, currentAppState);
    }
}

public class SelectStationScreen : SelectorScreen, IScreen
{
    public SelectStationScreen(List<string> choices)
    {
        Choices = choices;
    }

    public override AppState HandleInput(ConsoleKeyInfo keypress, AppState currentAppState)
    {
        if (keypress.Key == ConsoleKey.Enter)
            return AppState.ViewStats;
        return base.HandleInput(keypress, currentAppState);
    }

    public string GetCurrentChoice()
        => Choices[Current];
}
