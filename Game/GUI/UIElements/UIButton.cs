using MoonSharp.Interpreter;
using Raylib_cs;
public class UIButton : IGUIElement
{
    public Rectangle Rect { get; set; }
    public string Text;
    public DynValue OnClickAction;
    public Action? OnClickEvent;
    public Color NormalColor = Color.DarkGray;
    public Color HoverColor = Color.Gray;

    public UIButton(Table table)
    {
        Rect = new Rectangle(
            (float)(table.Get("x").CastToNumber() ?? 0),
            (float)(table.Get("y").CastToNumber() ?? 0),
            (float)(table.Get("w").CastToNumber() ?? 100),
            (float)(table.Get("h").CastToNumber() ?? 40)
        );
        Text = table.Get("text").String ?? "Button";
        OnClickAction = UIHelper.GetFunction(table, "OnClick", "OnSelect", "OnTouch", "Action");
    }


    public UIButton(Rectangle rect, string text, Action onClickEvent)
    {
        Rect = rect;
        Text = text;
        OnClickEvent = onClickEvent;
        NormalColor = new Color(70, 70, 80, 255);
        HoverColor = new Color(100, 100, 110, 255);
    }

    public void Update()
    {
        if (Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), Rect))
        {
            if (Raylib.IsMouseButtonPressed(MouseButton.Left) && OnClickAction?.Type == DataType.Function)
            {
                OnClickAction.Function.Call();
                OnClickEvent?.Invoke();
            }
        }
    }

    public void Draw()
    {
        bool isHovered = Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), Rect);
        Raylib.DrawRectangleRec(Rect, isHovered ? HoverColor : NormalColor);
        
        int textWidth = Raylib.MeasureText(Text, 20);
        int textX = (int)(Rect.X + (Rect.Width / 2) - (textWidth / 2));
        int textY = (int)(Rect.Y + (Rect.Height / 2) - 10);
        Raylib.DrawText(Text, textX, textY, 20, Color.White);
    }
    public void Unload() {}
}