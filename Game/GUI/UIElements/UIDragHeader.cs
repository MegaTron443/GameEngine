using System.Numerics;
using MoonSharp.Interpreter;
using Raylib_cs;
using System.Collections.Generic;

public class UIDragHeader : IGUIElement
{
    public Rectangle Rect { get; set; }
    private string title;
    private bool isDragging = false;
    private Vector2 lastMousePos;

    public UIDragHeader(Table table)
    {
        Rect = new Rectangle((float)table.Get("x").Number, (float)table.Get("y").Number, (float)table.Get("w").Number, (float)table.Get("h").Number);
        title = table.Get("text").String ?? "Drag Me";
    }

    public void Update()
    {
        Vector2 mouse = Raylib.GetMousePosition();
        
        List<IGUIElement>? myWindow = null;
        foreach (var window in GUIHandler.ActiveWindows.Values)
        {
            if (window.Contains(this))
            {
                myWindow = window;
                break;
            }
        }

        if (myWindow == null) return;

        if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(mouse, Rect))
        {
            isDragging = true;
            lastMousePos = mouse;
        }
        if (Raylib.IsMouseButtonReleased(MouseButton.Left)) isDragging = false;

        if (isDragging)
        {
            Vector2 delta = mouse - lastMousePos;
            lastMousePos = mouse;

            foreach (var element in myWindow)
            {
                Rectangle r = element.Rect;
                r.X += delta.X;
                r.Y += delta.Y;
                element.Rect = r;
            }
        }
    }

    public void Draw()
    {
        Raylib.DrawRectangleRec(Rect, new Color(50, 50, 60, 255));
        Raylib.DrawText(title, (int)Rect.X + 10, (int)Rect.Y + 5, 15, Color.White);
    }

    public void Unload() {}
}