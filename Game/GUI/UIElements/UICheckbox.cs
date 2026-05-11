using MoonSharp.Interpreter;
using Raylib_cs;

public class UICheckbox : IGUIElement
{
    public Rectangle Rect { get; set; }
    public bool IsChecked;
    public DynValue OnToggleAction;
    public Color BoxColor = Color.DarkGray;
    public Color CheckColor = Color.Green;

    public UICheckbox(Table table)
    {
        Rect = new Rectangle(
            (float)(table.Get("x").CastToNumber() ?? 0),
            (float)(table.Get("y").CastToNumber() ?? 0),
            (float)(table.Get("w").CastToNumber() ?? 20),
            (float)(table.Get("h").CastToNumber() ?? 20)
        );
        IsChecked = table.Get("checked").CastToBool();
        OnToggleAction = table.Get("OnToggle");
    }

    public void Update()
    {
        if (Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), Rect))
        {
            if (Raylib.IsMouseButtonPressed(MouseButton.Left))
            {
                IsChecked = !IsChecked;
                if (OnToggleAction?.Type == DataType.Function)
                {
                    OnToggleAction.Function.Call(IsChecked);
                }
            }
        }
    }

    public void Draw()
    {
        Raylib.DrawRectangleRec(Rect, BoxColor);
        if (IsChecked)
        {
            Rectangle checkRect = new Rectangle(Rect.X + 4, Rect.Y + 4, Rect.Width - 8, Rect.Height - 8);
            Raylib.DrawRectangleRec(checkRect, CheckColor);
        }
    }
    public void Unload() {}
}