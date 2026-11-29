namespace FSWeatherMonitor.ConsoleApp;

public static class InputHandler
{
    public static int HandleMenuInput(ConsoleKeyInfo keypress, int limit, int current)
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
}
