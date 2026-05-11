using MoonSharp.Interpreter;
using Raylib_cs;
using System;
using System.Numerics;

public class UISlider : IGUIElement
{
    public string ID = "";
    public Rectangle Rect { get; set; }
    public string Text;
    public float Value, MinValue, MaxValue;
    public DynValue OnChangeAction;
    
    private bool isDragging = false;

    public UISlider(Table table)
    {
        Rect = new Rectangle(
            (float)(table.Get("x").CastToNumber() ?? 0),
            (float)(table.Get("y").CastToNumber() ?? 0),
            (float)(table.Get("w").CastToNumber() ?? 150),
            (float)(table.Get("h").CastToNumber() ?? 20)
        );
        ID = table.Get("id").String ?? "";
        Text = table.Get("text").String ?? "Slider";
        MinValue = (float)(table.Get("min").CastToNumber() ?? 0);
        MaxValue = (float)(table.Get("max").CastToNumber() ?? 100);
        Value = (float)(table.Get("value").CastToNumber() ?? MinValue);
        OnChangeAction = UIHelper.GetFunction(table, "OnChange", "OnEdit", "OnUpdate", "Action");
    }

    public void Update()
    {
        Vector2 mouse = Raylib.GetMousePosition();

        if (Raylib.CheckCollisionPointRec(mouse, Rect) && Raylib.IsMouseButtonPressed(MouseButton.Left))
        {
            isDragging = true;
        }

        if (Raylib.IsMouseButtonReleased(MouseButton.Left))
        {
            isDragging = false;
        }

        if (isDragging)
        {
            float percentage = (mouse.X - Rect.X) / Rect.Width;
            percentage = Math.Clamp(percentage, 0f, 1f);

            float newValue = MinValue + (percentage * (MaxValue - MinValue));
            
            if ((int)newValue != (int)Value)
            {
                Value = newValue;
                if (OnChangeAction?.Type == DataType.Function)
                {
                    OnChangeAction.Function.Call((int)Value);
                }
            }
        }
    }

    public void Draw()
    {
        Raylib.DrawRectangleRec(Rect, Color.DarkGray);

        float percentage = (Value - MinValue) / (MaxValue - MinValue);
        Rectangle fillRect = new Rectangle(Rect.X, Rect.Y, Rect.Width * percentage, Rect.Height);
        Raylib.DrawRectangleRec(fillRect, Color.Green);

        Raylib.DrawRectangleLinesEx(Rect, 2, Color.Black);

        string display = $"{Text}: {(int)Value}";
        int textWidth = Raylib.MeasureText(display, 15);
        Raylib.DrawText(display, (int)(Rect.X + (Rect.Width / 2) - (textWidth / 2)), (int)(Rect.Y + 2), 15, Color.White);
    }
    public void Unload() {}
}