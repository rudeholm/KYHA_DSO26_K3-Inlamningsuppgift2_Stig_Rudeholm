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

    public static Panel PanelBuilder(IRenderable content, int width = 40, int height = 16)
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
                .BorderColor(Color.FromHex(Palette.Pink))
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

        return PanelBuilder(new Markup(BuildMenuString(menuOptions, current)), width, height);
    }
}
