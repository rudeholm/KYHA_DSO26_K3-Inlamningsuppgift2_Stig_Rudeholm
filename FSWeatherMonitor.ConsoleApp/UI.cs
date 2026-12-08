using FSWeatherMonitor.Core;
using FSWeatherMonitor.Core.Constants;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace FSWeatherMonitor.ConsoleApp;

public static class UI
{
    public static string BuildMenuString(Dictionary<AppState, string> mainMenuOptions, int current, char cursor = '\u27A4')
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

    public static Layout BuildLayout()
    {
        var layout = new Layout("Root").SplitColumns(
                new Layout("Left"),
                new Layout("Center").Size(100),
                new Layout("Right")
            );

        layout["Center"].SplitRows(
            new Layout("Top"),
            new Layout("Middle").Size(25),
            new Layout("Bottom")
            );

        layout["Left"].Update(new Panel("").NoBorder());
        layout["Right"].Update(new Panel("").NoBorder());

        layout["Top"].Update(new Panel("").NoBorder());
        layout["Bottom"].Update(new Panel("").NoBorder());

        return layout;
    }

    public static Panel BuildPanel(IRenderable content, int width = 60, int height = 16)
    {
        var panel = new Panel(
            Align.Center(
                new Panel(
                    new Padder(
                        content,
                        new Padding(4, 2)
                    )
                )
                { Width = width, Height = height }
                .BorderColor(Color.FromHex(Palette.DarkGrey))
            )
        ).NoBorder();

        return panel;

    }

    public static Panel BuildMenuPanel(Dictionary<AppState, string> menuOptions, int current)
    {
        var longest = 0;
        foreach (var option in menuOptions)
        {
            longest = Math.Max(longest, option.Value.Length);
        }
        var width = longest + 20;
        var height = menuOptions.Count + 8;

        return BuildPanel(new Markup(BuildMenuString(menuOptions, current)), width, height);
    }

    public static Table BuildStatisticsTable(Dictionary<string, string> stations)
    {
        var table = new Table();
        table.AddColumn("Station Name");
        foreach (var station in stations)
        {
            table.AddRow(station.Value);
        }
        return table;
    }

    public static Panel BuildLogoPanel(AppLogo logo)
    {
        return new Panel(
            new Padder(
                Align.Center(
                    new Rows(
                        new Markup(
                            logo.ToMarkupString()
                        ),
                        new Markup(
                            $"[{Palette.Blue}]Weather Monitor[/]"
                        )
                    )
                ),
                new Padding(0, 2, 0, 0)
            )
        ).NoBorder();
    }

    public static Panel BuildSelectorPanel(List<string> options, int current, int pageSize = 10, int offset = 0)
    {
        var longest = 0;
        foreach (var option in options)
        {
            longest = Math.Max(longest, option.Length);
        }
        var width = longest + 20;
        var height = Math.Min(options.Count, pageSize) + 8;

        var visibleOptions = options[offset..Math.Min(options.Count, pageSize)];

        return BuildPanel(new Markup(BuildSelectorString(visibleOptions, current)), width, height);
    }
    public static string BuildSelectorString(List<string> options, int current, char cursor = '\u27A4')
    {
        var selectionString = "";
        for (int i = 0; i < options.Count; i++)
        {
            if (i == current)
                selectionString += $"[White]{cursor}  {options[i]} [/]\n";
            else
                selectionString += $"[Green]   {options[i]} [/]\n";
        }
        return selectionString;
    }

    internal static Panel BuildBottomPanel(string contents)
    {
        return new Panel(
            Align.Center(
                new Markup(contents)
            )
        )
        .NoBorder();
    }
}