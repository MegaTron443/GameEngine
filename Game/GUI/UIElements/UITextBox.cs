using System;
using Raylib_cs;
using MoonSharp.Interpreter;
using System.Numerics;

public class UITextBox : IGUIElement
{
    public string ID = "";
    public Rectangle Rect { get; set; }
    public string Text = "";
    public bool IsFocused = false;
    
    private DynValue OnChangeAction;
    private int framesCounter = 0;

    public UITextBox(Table table)
    {
        Rect = new Rectangle(
            (float)(table.Get("x").CastToNumber() ?? 0),
            (float)(table.Get("y").CastToNumber() ?? 0),
            (float)(table.Get("w").CastToNumber() ?? 100),
            (float)(table.Get("h").CastToNumber() ?? 25)
        );
        
        ID = table.Get("id").String ?? "";
        Text = table.Get("text").String ?? "";
        
        OnChangeAction = UIHelper.GetFunction(table, "OnChange", "OnEdit", "OnUpdate");
    }

    public void Update()
    {
        Vector2 mouse = Raylib.GetMousePosition();

        if (Raylib.IsMouseButtonPressed(MouseButton.Left))
        {
            IsFocused = Raylib.CheckCollisionPointRec(mouse, Rect);
        }

        if (IsFocused)
        {
            framesCounter++;
            bool textChanged = false;

            int charPressed = Raylib.GetCharPressed();
            while (charPressed > 0)
            {
                if ((charPressed >= 32) && (charPressed <= 125))
                {
                    Text += (char)charPressed;
                    textChanged = true;
                }
                charPressed = Raylib.GetCharPressed();
            }

            if (Raylib.IsKeyPressed(KeyboardKey.Backspace) || Raylib.IsKeyPressedRepeat(KeyboardKey.Backspace))
            {
                if (Text.Length > 0)
                {
                    Text = Text.Substring(0, Text.Length - 1);
                    textChanged = true;
                }
            }

            if (textChanged && OnChangeAction != null && OnChangeAction.Type == DataType.Function)
            {
                OnChangeAction.Function.Call(Text);
            }
        }
        else
        {
            framesCounter = 0;
        }
    }

    public void Draw()
    {
        Raylib.DrawRectangleRec(Rect, new Color(45, 45, 50, 255));
        
        Raylib.DrawRectangleLinesEx(Rect, IsFocused ? 2 : 1, IsFocused ? Color.Green : Color.DarkGray);
        
        Raylib.DrawText(Text, (int)Rect.X + 5, (int)Rect.Y + 5, 15, Color.White);

        if (IsFocused && ((framesCounter / 20) % 2 == 0))
        {
            int textWidth = Raylib.MeasureText(Text, 15);
            Raylib.DrawRectangle((int)Rect.X + 8 + textWidth, (int)Rect.Y + 4, 2, 17, Color.White);
        }
    }

    public void Unload() {}
}