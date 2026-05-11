using System.Collections.Generic;
using MoonSharp.Interpreter;
using Raylib_cs;

public class UIPanel : IGUIElement
{
    public Rectangle Rect { get; set; }
    public Color Color;
    
    public List<IGUIElement> Children = new List<IGUIElement>();
    public bool IsScrollable;
    private float scrollOffset = 0f;

    public UIPanel(Table table)
    {
        Rect = new Rectangle((float)table.Get("x").Number, (float)table.Get("y").Number, (float)table.Get("w").Number, (float)table.Get("h").Number);
        
        Table cTable = table.Get("c").Table;
        if (cTable != null)
            Color = new Color((byte)cTable.Get(1).Number, (byte)cTable.Get(2).Number, (byte)cTable.Get(3).Number, (byte)cTable.Get(4).Number);
        else
            Color = new Color(40, 40, 40, 255);

        IsScrollable = table.Get("scrollable").Type == DataType.Boolean && table.Get("scrollable").Boolean;

        DynValue elements = table.Get("elements");
        if (elements != null && elements.Type == DataType.Table)
        {
            foreach (var pair in elements.Table.Pairs)
            {
                IGUIElement child = GUIHandler.CreateElement(pair.Value.Table);
                if (child != null) Children.Add(child);
            }
        }
    }

    public void Update()
    {
        if (IsScrollable && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), Rect))
        {
            float wheel = Raylib.GetMouseWheelMove();
            if (wheel != 0)
            {
                scrollOffset += wheel * 25f;

                float maxContentHeight = 0;
                foreach (var child in Children)
                {
                    float childBottom = child.Rect.Y + child.Rect.Height;
                    if (childBottom > maxContentHeight) 
                    {
                        maxContentHeight = childBottom;
                    }
                }

                maxContentHeight += 20;

                float minScroll = Rect.Height - maxContentHeight;

                if (minScroll > 0) minScroll = 0; 

                scrollOffset = Math.Clamp(scrollOffset, minScroll, 0);
            }
        }

        foreach (var child in Children)
        {
            Rectangle orig = child.Rect;
            child.Rect = new Rectangle(orig.X + Rect.X, orig.Y + Rect.Y + scrollOffset, orig.Width, orig.Height);
            child.Update();
            child.Rect = orig;
        }
    }

    public void Draw()
    {
        Raylib.DrawRectangleRec(Rect, Color);

        if (Children.Count > 0)
        {
            Raylib.BeginScissorMode((int)Rect.X, (int)Rect.Y, (int)Rect.Width, (int)Rect.Height);
            
            foreach (var child in Children)
            {
                Rectangle orig = child.Rect;
                child.Rect = new Rectangle(orig.X + Rect.X, orig.Y + Rect.Y + scrollOffset, orig.Width, orig.Height);
                child.Draw();
                child.Rect = orig; 
            }
            
            Raylib.EndScissorMode();
        }
    }
    
    public void Unload() {}
}