using System;

public static class LevelManager
{
    public static string CurrentWorld { get; set; } = "WorldMap";
    public static int CurrentX { get; set; } = 0;
    public static int CurrentY { get; set; } = 0;

    public static Action<string>? OnWorldLoadRequested;
    public static Action<int, int>? OnRoomShiftRequested;

    public static void RequestWorldLoad(string worldName)
    {
        OnWorldLoadRequested?.Invoke(worldName);
    }

    public static void RequestRoomShift(int x, int y)
    {
        OnRoomShiftRequested?.Invoke(x, y);
    }
}