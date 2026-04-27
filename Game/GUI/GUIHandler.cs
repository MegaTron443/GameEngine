using MoonSharp.Interpreter;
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

                if (type == "button") ActiveUI.Add(new UIButton(data));
                else if (type == "label") ActiveUI.Add(new UILabel(data));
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