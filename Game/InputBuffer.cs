using Raylib_cs;

public static class InputBuffer
{
    private static HashSet<KeyboardKey> _pressedKeys = new HashSet<KeyboardKey>();
    private static HashSet<MouseButton> _pressedMouseButtons = new HashSet<MouseButton>();

    public static void PollVisualFrame()
    {
        int key = Raylib.GetKeyPressed();
        while (key != 0)
        {
            _pressedKeys.Add((KeyboardKey)key);
            key = Raylib.GetKeyPressed();
        }

        if (Raylib.IsMouseButtonPressed(MouseButton.Left)) _pressedMouseButtons.Add(MouseButton.Left);
        if (Raylib.IsMouseButtonPressed(MouseButton.Right)) _pressedMouseButtons.Add(MouseButton.Right);
    }

    public static bool IsKeyPressed(KeyboardKey key)
    {
        return _pressedKeys.Contains(key);
    }

    public static bool IsMouseButtonPressed(MouseButton button)
    {
        return _pressedMouseButtons.Contains(button);
    }

    public static void Consume()
    {
        _pressedKeys.Clear();
        _pressedMouseButtons.Clear();
    }
}