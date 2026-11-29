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

var layout = new Layout("Root");

layout.SplitColumns(
        new Layout("Left"),
        new Layout("Center").Size(100),
        new Layout("Right")
    );

layout["Left"].Update(new Panel("").NoBorder());
layout["Right"].Update(new Panel("").NoBorder());

var content = "content";

var panel = new Panel(
    Align.Center(
        new Panel(
            new Padder(
                new Markup(content),
                new Padding(4, 2)
            )
        )
        { Width = 40, Height = 12 }
        .NoBorder()
    )
).NoBorder();

layout["Center"].Update(panel);

AnsiConsole.Write(layout);
