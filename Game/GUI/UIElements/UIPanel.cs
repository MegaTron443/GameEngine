using System;
using System.Collections.Generic;
using System.Numerics;
using MoonSharp.Interpreter;
using Raylib_cs;

public class UIPanel : IGUIElement
{
    public Rectangle Rect { get; set; }
    public Color Color;
    
    public List<IGUIElement> Children = new List<IGUIElement>();
    public bool IsScrollable;
    
    private Vector2 scrollOffset = Vector2.Zero; 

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
    
    public UIPanel(Rectangle rect, Color color, bool isScrollable = false)
    {
        Rect = rect;
        Color = color;
        IsScrollable = isScrollable;
    }

    public void Update()
    {
        if (IsScrollable && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), Rect))
        {
            float wheel = Raylib.GetMouseWheelMove();
            if (wheel != 0)
            {
                if (Raylib.IsKeyDown(KeyboardKey.LeftShift))
                    scrollOffset.X += wheel * 25f;
                else
                    scrollOffset.Y += wheel * 25f;
            }

            if (Raylib.IsMouseButtonDown(MouseButton.Middle) || Raylib.IsMouseButtonDown(MouseButton.Right))
            {
                Vector2 delta = Raylib.GetMouseDelta();
                scrollOffset.X += delta.X;
                scrollOffset.Y += delta.Y;
            }

            float maxContentHeight = 0;
            float maxContentWidth = 0;
            foreach (var child in Children)
            {
                float childBottom = child.Rect.Y + child.Rect.Height;
                float childRight = child.Rect.X + child.Rect.Width;
                
                if (childBottom > maxContentHeight) maxContentHeight = childBottom;
                if (childRight > maxContentWidth) maxContentWidth = childRight;
            }

            maxContentHeight += 20;
            maxContentWidth += 20;

            float minScrollY = Rect.Height - maxContentHeight;
            if (minScrollY > 0) minScrollY = 0; 
            scrollOffset.Y = Math.Clamp(scrollOffset.Y, minScrollY, 0);

            float minScrollX = Rect.Width - maxContentWidth;
            if (minScrollX > 0) minScrollX = 0; 
            scrollOffset.X = Math.Clamp(scrollOffset.X, minScrollX, 0);
        }

        foreach (var child in Children)
        {
            Rectangle orig = child.Rect;
            child.Rect = new Rectangle(orig.X + Rect.X + scrollOffset.X, orig.Y + Rect.Y + scrollOffset.Y, orig.Width, orig.Height);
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
                child.Rect = new Rectangle(orig.X + Rect.X + scrollOffset.X, orig.Y + Rect.Y + scrollOffset.Y, orig.Width, orig.Height);
                child.Draw();
                child.Rect = orig; 
            }
            
            Raylib.EndScissorMode();
        }
    }
    
    public void Unload() {}
}