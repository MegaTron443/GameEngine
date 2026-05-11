using MoonSharp.Interpreter;
using Raylib_cs;
using System;
using System.Numerics;

public class UIColorWheel : IGUIElement
{
    public Rectangle Rect { get; set; }
    public Color SelectedColor = Color.White;
    public DynValue OnColorSelect;
    
    private Texture2D wheelTexture;
    private float radius;
    private Vector2 center;
    private bool isDragging = false;

    public UIColorWheel(Table table)
    {
        float x = (float)(table.Get("x").CastToNumber() ?? 0);
        float y = (float)(table.Get("y").CastToNumber() ?? 0);
        radius = (float)(table.Get("r").CastToNumber() ?? 50);
        
        Rect = new Rectangle(x, y, radius * 2, radius * 2);
        center = new Vector2(x + radius, y + radius);
        OnColorSelect = table.Get("OnSelect");

        GenerateWheelTexture();
    }

    private void GenerateWheelTexture()
    {
        Image img = Raylib.GenImageColor((int)(radius * 2), (int)(radius * 2), Color.Blank);
        for (int y = 0; y < img.Height; y++)
        {
            for (int x = 0; x < img.Width; x++)
            {
                float dx = x - radius;
                float dy = y - radius;
                float distance = (float)Math.Sqrt(dx * dx + dy * dy);

                if (distance <= radius)
                {
                    float angle = (float)(Math.Atan2(dy, dx) * 180 / Math.PI);
                    if (angle < 0) angle += 360;

                    float saturation = distance / radius;
                    
                    Color c = Raylib.ColorFromHSV(angle, saturation, 1.0f);
                    Raylib.ImageDrawPixel(ref img, x, y, c);
                }
            }
        }
        wheelTexture = Raylib.LoadTextureFromImage(img);
        Raylib.UnloadImage(img);
    }

    public void Update()
    {
        Vector2 mouse = Raylib.GetMousePosition();
        float dx = mouse.X - center.X;
        float dy = mouse.Y - center.Y;
        float distance = (float)Math.Sqrt(dx * dx + dy * dy);

        if (Raylib.IsMouseButtonPressed(MouseButton.Left) && distance <= radius) isDragging = true;
        if (Raylib.IsMouseButtonReleased(MouseButton.Left)) isDragging = false;

        if (isDragging)
        {
            if (distance > radius) distance = radius;

            float angle = (float)(Math.Atan2(dy, dx) * 180 / Math.PI);
            if (angle < 0) angle += 360;

            SelectedColor = Raylib.ColorFromHSV(angle, distance / radius, 1.0f);

            if (OnColorSelect?.Type == DataType.Function)
            {
                Table colorTable = new Table(ScriptManager.Lua);
                colorTable.Set(1, DynValue.NewNumber(SelectedColor.R));
                colorTable.Set(2, DynValue.NewNumber(SelectedColor.G));
                colorTable.Set(3, DynValue.NewNumber(SelectedColor.B));
                colorTable.Set(4, DynValue.NewNumber(SelectedColor.A));
                string hexString = $"#{SelectedColor.R:X2}{SelectedColor.G:X2}{SelectedColor.B:X2}";
                OnColorSelect.Function.Call(colorTable, hexString);
            }
        }
    }

    public void Draw()
    {
        Raylib.DrawTexture(wheelTexture, (int)Rect.X, (int)Rect.Y, Color.White);
        
        Raylib.DrawRectangle((int)(Rect.X + Rect.Width + 10), (int)Rect.Y, 30, 30, SelectedColor);
        Raylib.DrawRectangleLines((int)(Rect.X + Rect.Width + 10), (int)Rect.Y, 30, 30, Color.Black);
    }

    public void Unload()
    {
        Raylib.UnloadTexture(wheelTexture);
    }

}