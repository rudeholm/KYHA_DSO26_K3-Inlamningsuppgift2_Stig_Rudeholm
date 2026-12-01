namespace FSWeatherMonitor.Core.Constants;

public class AppLogo
{
    public const string Graphic = """
┏╾┄───┐┏╾┄───┐┏╾┄─┐┏╾┄─┐  ┏╾┄───┐┏╾┄───┐┏╾┄───┐┏╾┄───┐
┊  ──┬┘┊  ┼  │┊   │┊   │  ┊  └──┤┊  ┼  │┊  ──┬┘┊  ──┬┘
│  ┌─┘ │  ╷  ││   ││   ├─┐├──┐  ││  ╷  ││  ┌─┘ │  ──┴┐
└─┄┛   └──┴─┄┛└──┄┛└────┄┛└────┄┛└──┴─┄┛└─┄┛   └────┄┛
""";
    public const string ColorMask = """
11E666611E666611E6611E666611E666611E666611E666611E6666
E666666E66E666E6666E666666E666666E66E666E666666E666666
666666666666666666666666666666666666666666666666666666
666EE6666666EE666EE66666EE66666EE66666EE666EE6666666EE
""";
    public string ToMarkupString()
    {
        string markupString = "";
        char? last = null;
        for (int i = 0; i < Graphic.Length; i++)
        {
            char current = ColorMask[i % ColorMask.Length];
            char next = ColorMask[(i + 1) % ColorMask.Length];

            if ("\n\t\r".Contains(Graphic[i]) is false)
            {

                if (last is null || last != current)
                {
                    string hexIndex = ColorMask[i % ColorMask.Length].ToString();
                    int ColorIndex = Convert.ToInt32(hexIndex, 16);
                    string colorCode = Palette.All[ColorIndex];
                    markupString += $"[{colorCode}]";
                }

                markupString += $"{Graphic[i]}";

                if (current != next || i == Graphic.Length - 1)
                {
                    markupString += "[/]";
                }

            }
            else
            {
                markupString += $"{Graphic[i]}";

            }
            last = current;
        }

        return markupString;
    }


}
