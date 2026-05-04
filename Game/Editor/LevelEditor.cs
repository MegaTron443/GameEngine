using Raylib_cs;
using MoonSharp.Interpreter;
using System;
using System.Numerics;

public class LevelEditor
{
    public int GridSize = 50; 
    public int BrushWidth = 50;
    public int BrushHeight = 50;
    public string SelectedBrush = "platform";

    public void SetBrush(string brushName) => SelectedBrush = brushName;
    public void SetGridSize(int size) => GridSize = Math.Max(1, size);
    public void SetBrushWidth(int w) => BrushWidth = w;
    public void SetBrushHeight(int h) => BrushHeight = h;

    public void Update()
    {
        if (Raylib.GetMousePosition().X < 200) return;

        Vector2 mouse = Raylib.GetMousePosition();
        
        // Grid Math
        float snapX = (float)Math.Floor(mouse.X / GridSize) * GridSize;
        float snapY = (float)Math.Floor(mouse.Y / GridSize) * GridSize;

        if (Raylib.IsMouseButtonPressed(MouseButton.Left))
        {
            AddObjectToLevel(snapX, snapY);
        }
    }

    private void AddObjectToLevel(float x, float y)
    {
        string world = LevelManager.CurrentWorld;
        string coord = $"{LevelManager.CurrentX},{LevelManager.CurrentY}";

        Table worldMap = ScriptManager.GetTable(world);
        var levelData = worldMap.Get(coord);
        if (levelData.IsNil()) return;

        Table objectsList = levelData.Table.Get("Objects").Table;

        Table newObj = new Table(ScriptManager.Lua);
        newObj["type"] = SelectedBrush;
        newObj["x"] = x;
        newObj["y"] = y;
        
        newObj["w"] = BrushWidth;
        newObj["h"] = BrushHeight;

        Table colorTable = new Table(ScriptManager.Lua);
        colorTable.Append(DynValue.NewNumber(100)); 
        colorTable.Append(DynValue.NewNumber(100)); 
        colorTable.Append(DynValue.NewNumber(100)); 
        colorTable.Append(DynValue.NewNumber(255)); 
        newObj["c"] = colorTable;

        objectsList.Append(DynValue.NewTable(newObj));

        LevelManager.RequestWorldLoad(world);
    }

    public void Draw()
    {
        Vector2 mouse = Raylib.GetMousePosition();
        if (mouse.X > 200) 
        {
            float snapX = (float)Math.Floor(mouse.X / GridSize) * GridSize;
            float snapY = (float)Math.Floor(mouse.Y / GridSize) * GridSize;

            Raylib.DrawRectangleLines((int)snapX, (int)snapY, BrushWidth, BrushHeight, Color.Yellow);
        }
    }
}