using Raylib_cs;
using MoonSharp.Interpreter;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;

public class UICodeEditor : IGUIElement
{
    public string ID = "";
    public Rectangle Rect { get; set; }
    public bool IsFocused = false;
    public int ScrollLine = 0;
    public float ScrollPixelX = 0f;
    public List<string> Lines = new List<string>() { "" };
    
    public int CursorX = 0;
    public int CursorY = 0;
    
    private DynValue OnChangeAction;
    private Table _luaTable;
    private float blinkTimer = 0f;
    private int fontSize = 20;

    public UICodeEditor(Table table)
    {
        _luaTable = table;
        ID = table.Get("id").String ?? "";
        Rect = new Rectangle(
            (float)table.Get("x").Number, 
            (float)table.Get("y").Number,
            (float)table.Get("w").Number,
            (float)table.Get("h").Number
        );

        OnChangeAction = UIHelper.GetFunction(table, "OnChange", "OnEdit");

        string startingText = table.Get("text").String ?? "";
        if (!string.IsNullOrEmpty(startingText))
        {
            var rawLines = startingText.Replace("\r", "").Split('\n').ToList();

            while (rawLines.Count > 0 && string.IsNullOrWhiteSpace(rawLines[0])) rawLines.RemoveAt(0);
            while (rawLines.Count > 0 && string.IsNullOrWhiteSpace(rawLines[rawLines.Count - 1])) rawLines.RemoveAt(rawLines.Count - 1);

            int minIndent = int.MaxValue;
            foreach (var line in rawLines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                int indent = line.TakeWhile(c => c == ' ' || c == '\t').Count();
                if (indent < minIndent) minIndent = indent;
            }

            Lines = new List<string>();
            foreach (var line in rawLines)
            {
                if (line.Length >= minIndent)
                    Lines.Add(line.Substring(minIndent));
                else
                    Lines.Add("");
            }
        }
        
        if (Lines.Count == 0) Lines.Add("");
    }

    public void Update()
    {
        Vector2 mouse = Raylib.GetMousePosition();
        if (Raylib.IsMouseButtonPressed(MouseButton.Left))
        {
            IsFocused = Raylib.CheckCollisionPointRec(mouse, Rect);
        }

        if (!IsFocused) return;

        blinkTimer += Raylib.GetFrameTime();
        HandleTyping();
        HandleNavigation();
    }

    private void HandleTyping()
    {
        bool changed = false;

        int charPressed = Raylib.GetCharPressed();
        while (charPressed > 0)
        {
            if (charPressed >= 32 && charPressed <= 125)
            {
                Lines[CursorY] = Lines[CursorY].Insert(CursorX, ((char)charPressed).ToString());
                CursorX++;
                changed = true;
            }
            charPressed = Raylib.GetCharPressed();
        }

        if (Raylib.IsKeyPressed(KeyboardKey.Enter))
        {
            string currentLine = Lines[CursorY];
            string remainder = currentLine.Substring(CursorX);
            Lines[CursorY] = currentLine.Substring(0, CursorX);
            
            CursorY++;
            Lines.Insert(CursorY, remainder);
            CursorX = 0;
            changed = true;
        }

        if (Raylib.IsKeyPressed(KeyboardKey.Backspace) || Raylib.IsKeyPressedRepeat(KeyboardKey.Backspace))
        {
            if (CursorX > 0)
            {
                Lines[CursorY] = Lines[CursorY].Remove(CursorX - 1, 1);
                CursorX--;
                changed = true;
            }
            else if (CursorY > 0)
            {
                int prevLength = Lines[CursorY - 1].Length;
                Lines[CursorY - 1] += Lines[CursorY];
                Lines.RemoveAt(CursorY);
                CursorY--;
                CursorX = prevLength;
                changed = true;
            }
        }

        if (Raylib.IsKeyPressed(KeyboardKey.Delete) || Raylib.IsKeyPressedRepeat(KeyboardKey.Delete))
        {
            if (CursorX < Lines[CursorY].Length) 
            {
                Lines[CursorY] = Lines[CursorY].Remove(CursorX, 1);
                changed = true;
            }
            else if (CursorY < Lines.Count - 1) 
            {
                Lines[CursorY] += Lines[CursorY + 1];
                Lines.RemoveAt(CursorY + 1);
                changed = true;
            }
        }

        if (Raylib.IsKeyPressed(KeyboardKey.Tab) || Raylib.IsKeyPressedRepeat(KeyboardKey.Tab))
        {
            Lines[CursorY] = Lines[CursorY].Insert(CursorX, "    ");
            CursorX += 4;
            changed = true;
        }

        if (changed)
        {
            blinkTimer = 0;
            string fullText = string.Join("\n", Lines);
            if (OnChangeAction != null) ScriptManager.Lua.Call(OnChangeAction, fullText);
        }
    }

    private void HandleNavigation()
    {
        if (Raylib.IsKeyPressed(KeyboardKey.Left) || Raylib.IsKeyPressedRepeat(KeyboardKey.Left))
        {
            if (CursorX > 0) CursorX--;
            else if (CursorY > 0) { CursorY--; CursorX = Lines[CursorY].Length; }
            blinkTimer = 0;
        }
        if (Raylib.IsKeyPressed(KeyboardKey.Right) || Raylib.IsKeyPressedRepeat(KeyboardKey.Right))
        {
            if (CursorX < Lines[CursorY].Length) CursorX++;
            else if (CursorY < Lines.Count - 1) { CursorY++; CursorX = 0; }
            blinkTimer = 0;
        }
        if (Raylib.IsKeyPressed(KeyboardKey.Up) || Raylib.IsKeyPressedRepeat(KeyboardKey.Up))
        {
            if (CursorY > 0) CursorY--;
            CursorX = Math.Min(CursorX, Lines[CursorY].Length);
            blinkTimer = 0;
        }
        if (Raylib.IsKeyPressed(KeyboardKey.Down) || Raylib.IsKeyPressedRepeat(KeyboardKey.Down))
        {
            if (CursorY < Lines.Count - 1) CursorY++;
            CursorX = Math.Min(CursorX, Lines[CursorY].Length);
            blinkTimer = 0;
        }
    }

    public void Draw()
    {
        Raylib.DrawRectangleRec(Rect, new Color(30, 30, 35, 255));
        
        float gutterWidth = 35f;
        int spacing = fontSize + 4;
        
        int visibleLines = (int)(Rect.Height / spacing);
        if (CursorY < ScrollLine) ScrollLine = CursorY;
        if (CursorY >= ScrollLine + visibleLines) ScrollLine = CursorY - visibleLines + 1;

        string textBeforeCursor = Lines[CursorY].Substring(0, CursorX);
        int cursorXPixel = Raylib.MeasureText(textBeforeCursor, fontSize);
        float visibleTextWidth = Rect.Width - gutterWidth - 15;

        if (cursorXPixel < ScrollPixelX) ScrollPixelX = cursorXPixel;
        if (cursorXPixel > ScrollPixelX + visibleTextWidth) ScrollPixelX = cursorXPixel - visibleTextWidth;

        float textX = Rect.X + gutterWidth + 5 - ScrollPixelX;
        float textY = Rect.Y + 5 - (ScrollLine * spacing);

        Raylib.BeginScissorMode((int)(Rect.X + gutterWidth), (int)Rect.Y, (int)(Rect.Width - gutterWidth), (int)Rect.Height);
        
        for (int i = 0; i < Lines.Count; i++)
        {
            Raylib.DrawText(Lines[i], (int)textX, (int)textY + (i * spacing), fontSize, Color.RayWhite);
        }

        if (IsFocused && blinkTimer % 1.0f < 0.5f)
        {
            Raylib.DrawRectangle((int)(textX + cursorXPixel), (int)(textY + (CursorY * spacing)), 2, fontSize, Color.White);
        }
        Raylib.EndScissorMode();

        Raylib.BeginScissorMode((int)Rect.X, (int)Rect.Y, (int)gutterWidth, (int)Rect.Height);
        Raylib.DrawRectangle((int)Rect.X, (int)Rect.Y, (int)gutterWidth, (int)Rect.Height, new Color(45, 45, 50, 255)); // Draw gutter background
        
        for (int i = 0; i < Lines.Count; i++)
        {
            Raylib.DrawText((i + 1).ToString(), (int)Rect.X + 5, (int)textY + (i * spacing), fontSize - 4, Color.DarkGray);
        }
        Raylib.EndScissorMode();

        Raylib.DrawRectangleLinesEx(Rect, IsFocused ? 2 : 1, IsFocused ? Color.Yellow : Color.DarkGray);
    }

    public void Unload() {}
}