using MoonSharp.Interpreter;
using Raylib_cs;
using System.Collections.Generic;

[MoonSharpUserData]
public class GUIHandler
{
    private List<IGUIElement> ActiveUI = new List<IGUIElement>();

    private Table? pendingScreen = null;
    private bool pendingClear = false;

    public void LoadScreen(Table uiTable)
    {
        pendingScreen = uiTable;
    }

    public void LoadScreenByName(string screenName)
    {
        Table screenTable = ScriptManager.GetTable(screenName);
        
        if (screenTable != null)
        {
            pendingScreen = screenTable; 
            Console.WriteLine($"[GUI] Swapped to screen: {screenName}");
        }
        else
        {
            Console.WriteLine($"[GUI ERROR] Could not find screen table named: {screenName}");
        }
    }

    public void Clear() 
    {
        pendingClear = true;
    }

    public void Update() 
    {
        if (pendingClear)
        {
            ActiveUI.Clear();
            pendingClear = false;
        }

        if (pendingScreen != null)
        {
            ActiveUI.Clear();
            foreach (var val in pendingScreen.Values)
            {
                if (val.Type != DataType.Table) continue;
                Table data = val.Table;
                string type = data.Get("type").String;
                switch (type)
                {
                    case "button":
                        ActiveUI.Add(new UIButton(data));
                        break;
                    case "label":
                        ActiveUI.Add(new UILabel(data));
                        break;
                    case "checkbox":
                        ActiveUI.Add(new UICheckbox(data));
                        break;
                    case "image":
                        ActiveUI.Add(new UIImage(data));
                        break;
                    case "panel":
                        ActiveUI.Add(new UIPanel(data));
                        break;
                    case "list":
                        ActiveUI.Add(new UIList(data));
                        break;
                    case "slider":
                        ActiveUI.Add(new UISlider(data));
                        break;
                }
            }
            pendingScreen = null;
        }

        foreach (var element in ActiveUI) 
        {
            element.Update(); 
        }
    }

    public void Draw() 
    {
        foreach (var element in ActiveUI) 
        {
            element.Draw(); 
        }
    }
}