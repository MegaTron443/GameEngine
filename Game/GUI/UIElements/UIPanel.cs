using MoonSharp.Interpreter;
using Raylib_cs;
using System.Collections.Generic;

public class UIPanel : IGUIElement
{
    public Rectangle Rect;
    public Color BackgroundColor;
    public DynValue OnClickAction;
    
    private List<IGUIElement> Children = new List<IGUIElement>();

    public UIPanel(Table table)
    {
        Rect = new Rectangle(
            (float)(table.Get("x").CastToNumber() ?? 0),
            (float)(table.Get("y").CastToNumber() ?? 0),
            (float)(table.Get("w").CastToNumber() ?? 100),
            (float)(table.Get("h").CastToNumber() ?? 100)
        );
        
        BackgroundColor = GetColorFromLua(table.Get("c"));
        OnClickAction = table.Get("OnClick");

        var childrenTable = table.Get("children");
        if (childrenTable.Type == DataType.Table)
        {
            foreach (var val in childrenTable.Table.Values)
            {
                if (val.Type != DataType.Table) continue;
                Table childData = val.Table;
                string type = childData.Get("type").String;

                if (type == "label") Children.Add(new UILabel(childData));
                else if (type == "checkbox") Children.Add(new UICheckbox(childData));
                else if (type == "image") Children.Add(new UIImage(childData));
            }
        }
    }

    public void Update()
    {
        if (Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), Rect))
        {
            if (Raylib.IsMouseButtonPressed(MouseButton.Left) && OnClickAction?.Type == DataType.Function)
            {
                OnClickAction.Function.Call();
            }
        }

        foreach (var child in Children) child.Update();
    }

    public void Draw()
    {
        Raylib.DrawRectangleRec(Rect, BackgroundColor);

        foreach (var child in Children) child.Draw();
    }

    private Color GetColorFromLua(DynValue c)
    {
        if (c.Type == DataType.Table)
            return new Color((byte)c.Table.Get(1).Number, (byte)c.Table.Get(2).Number, (byte)c.Table.Get(3).Number, (byte)c.Table.Get(4).Number);
        return new Color(0, 0, 0, 0);
    }
}