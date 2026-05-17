using MoonSharp.Interpreter;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;

public static class GUIHandler
{
    public static Dictionary<string, List<IGUIElement>> ActiveWindows = new Dictionary<string, List<IGUIElement>>();
    
    private static List<string> windowsToOpen = new List<string>();
    private static List<string> windowsToClose = new List<string>();
    private static bool clearAllRequested = false;

    public static void OpenWindow(string name) => windowsToOpen.Add(name);
    public static void CloseWindow(string name) => windowsToClose.Add(name);
    public static void Clear() => clearAllRequested = true;

    public static void Update()
    {
        if (clearAllRequested)
        {
            ActiveWindows.Clear();
            clearAllRequested = false;
        }
        foreach (var name in windowsToClose) ActiveWindows.Remove(name);
        windowsToClose.Clear();

        foreach (var name in windowsToOpen)
        {
            Table table = ScriptManager.GetTable(name);
            if (table != null)
            {
                ActiveWindows[name] = ParseTable(table);
                Console.WriteLine($"[GUI] Opened Window: {name}");
            }
        }
        windowsToOpen.Clear();

        foreach (var window in ActiveWindows.Values)
        {
            foreach (var element in window) element.Update();
        }
        foreach (var name in windowsToClose) 
        {
            if (ActiveWindows.ContainsKey(name))
            {
                foreach (var element in ActiveWindows[name]) element.Unload(); 
                ActiveWindows.Remove(name);
            }
        }
    }

    public static bool IsAnyTextBoxFocused()
    {
        foreach (var window in ActiveWindows.Values)
        {
            foreach (var element in window)
            {
                if (element is UITextBox tb && tb.IsFocused) return true;
                if (element is UICodeEditor ce && ce.IsFocused) return true;

            }
        }
        return false;
    }

    public static void Draw()
    {
        foreach (var window in ActiveWindows.Values)
        {
            foreach (var element in window) element.Draw();
        }
    }

    private static List<IGUIElement> ParseTable(Table table)
    {
        List<IGUIElement> elements = new List<IGUIElement>();
        foreach (var val in table.Values)
        {
            if (val.Type != DataType.Table) continue;
            
            Table data = val.Table;
            IGUIElement newElement = CreateElement(data);
            
            if (newElement != null)
            {
                elements.Add(newElement);
            }
            else
            {
                string badType = data.Get("type").String ?? "MISSING TYPE";
                Console.WriteLine($"[GUI WARNING] Ignored unknown or invalid UI element type: '{badType}'");
            }
        }
        return elements;
    }

    public static IGUIElement CreateElement(Table table)
    {
        string type = table.Get("type").String ?? "";
        if (type == "button") return new UIButton(table);
        else if (type == "label") return new UILabel(table);
        else if (type == "panel") return new UIPanel(table);
        else if (type == "list") return new UIList(table);
        else if (type == "slider") return new UISlider(table);
        else if (type == "textbox") return new UITextBox(table);
        else if (type == "colorwheel") return new UIColorWheel(table);
        else if (type == "code_editor") return new UICodeEditor(table);
        else if (type == "header") return new UIDragHeader(table);
        else if (type == "git_tree") return new UIGitTree(table);
        return null;
    }

    public static bool IsMouseOverUI()
    {
        Vector2 mouse = Raylib.GetMousePosition();

        foreach (var window in ActiveWindows.Values)
        {
            foreach (var element in window)
            {
                if (Raylib.CheckCollisionPointRec(mouse, element.Rect))
                {
                    return true;
                }
            }
        }

        return false;
    }

    public static void SetTextBoxText(string id, string newText)
    {
        foreach (var window in ActiveWindows.Values)
        {
            foreach (var element in window)
            {
                if (element is UITextBox tb && tb.ID == id)
                {
                    tb.Text = newText;
                    return;
                }
            }
        }
    }

    public static void SetSliderValue(string id, float val)
    {
        foreach (var window in ActiveWindows.Values)
        {
            foreach (var element in window)
            {
                if (element is UISlider s && s.ID == id)
                {
                    s.Value = Math.Clamp(val, s.MinValue, s.MaxValue);
                    return;
                }
            }
        }
    }
}