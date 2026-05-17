using Raylib_cs;
using MoonSharp.Interpreter;
using System;
using System.Numerics;

public class LevelEditor
{
    public EditorGitManager Git { get; private set; }
    private WorldRenderMap renderMapCache = new WorldRenderMap();
    // --- Configuration ---
    public int GridSize = 50; 
    public int BrushWidth = 50;
    public int BrushHeight = 50;
    public string SelectedBrush = "platform";
    public int PanelWidth = 200;
    public Table CurrentBrushColor;
    
    // --- Editor State ---
    public int UICooldown = 0;
    public Table InspectedObject = null;
    
    // --- Tool State System ---
    public enum EditorTool { Paint, Inspect, Move, Resize, Erase }
    public EditorTool CurrentTool = EditorTool.Paint;
    public enum MapTool { None, Map, MiniMap, GIT}
    public MapTool CurrentMap = MapTool.None;
    private float MapSize = 1f;
    public enum Axis { None, X, Y, Both }
    private float startDragX, startDragY;
    private float startResizeW, startResizeH;
    public Axis DragAxis = Axis.None;
    public Axis ResizeAxis = Axis.None;
    private Vector2 dragOffset;
    public bool IsDragging = false;
    public bool IsResizing = false;

    // --- API for Lua ---
    public void SetBrush(string brushName) => SelectedBrush = brushName;
    public void SetGridSize(int size) => GridSize = Math.Max(1, size);
    public void SetBrushWidth(int w) => BrushWidth = w;
    public void SetBrushHeight(int h) => BrushHeight = h;
    public void SetPanelWidth(int w) => PanelWidth = w;
    public void SetBrushColor(Table c) => CurrentBrushColor = c;
    public void SetTool(string toolName) => setTool(toolName);

    public delegate void LevelHandler(int xOffSet, int yOffSet);
    public event LevelHandler? OnLevelShift;

    public LevelEditor()
    {
        Git = new EditorGitManager(this);
    }

    private void setTool(string toolName)
    {
        if (toolName == "paint") CurrentTool = EditorTool.Paint;
        else if (toolName == "erase") CurrentTool = EditorTool.Erase;
        else if (toolName == "inspect") CurrentTool = EditorTool.Inspect;
        else if (toolName == "move") CurrentTool = EditorTool.Move;
        else if (toolName == "resize") CurrentTool = EditorTool.Resize;
        Console.WriteLine($"[EDITOR] Switched to {CurrentTool} tool");
    }

    private void cycleThroughMap()
    {
        int totalModes = Enum.GetNames(typeof(MapTool)).Length;
        CurrentMap = (MapTool)(((int)CurrentMap + 1) % totalModes);
        
        if (CurrentMap == MapTool.GIT)
        {
            ScriptManager.Lua.Call(ScriptManager.Lua.Globals["OpenGitUI"]);
        }
        else
        {
            GUIHandler.CloseWindow("GitUI");
        }
        Console.WriteLine($"[EDITOR] Cycled Map Mode to: {CurrentMap}");
    }

    public void Update(Engine engine)
    {
        if (GUIHandler.IsMouseOverUI()) 
        {
            UICooldown = 10; 
            return; 
        }
        if (UICooldown > 0)
        {
            UICooldown--;
            return;
        }
        Vector2 mouse = Raylib.GetMousePosition();

        if (!GUIHandler.IsAnyTextBoxFocused()) 
        {
            //Git handling
            if (Raylib.IsKeyPressed(KeyboardKey.Z) && Raylib.IsKeyDown(KeyboardKey.LeftControl)) Git.Undo();
            if (Raylib.IsKeyPressed(KeyboardKey.Y) && Raylib.IsKeyDown(KeyboardKey.LeftControl)) Git.Redo();
            //Tools handling
            if (Raylib.IsKeyPressed(KeyboardKey.P)) setTool("paint");
            if (Raylib.IsKeyPressed(KeyboardKey.E)) setTool("erase");
            if (Raylib.IsKeyPressed(KeyboardKey.M)) setTool("move");
            if (Raylib.IsKeyPressed(KeyboardKey.R)) setTool("resize");
            if (Raylib.IsKeyPressed(KeyboardKey.I)) setTool("inspect");
            //Map Handling
            if (Raylib.IsKeyPressed(KeyboardKey.Tab)) cycleThroughMap();
            //Map Movement Handling
            if (Raylib.IsKeyPressed(KeyboardKey.Left)) OnLevelShift?.Invoke(-1, 0);
            if (Raylib.IsKeyPressed(KeyboardKey.Right)) OnLevelShift?.Invoke(1, 0);
            if (Raylib.IsKeyPressed(KeyboardKey.Up)) OnLevelShift?.Invoke(0, 1);
            if (Raylib.IsKeyPressed(KeyboardKey.Down)) OnLevelShift?.Invoke(0, -1);
            if (CurrentMap == MapTool.Map || CurrentMap == MapTool.GIT)
            {
                float df = Raylib.GetMouseWheelMove();
                HandleMapSize(df);
            }
        }

        if (Raylib.IsMouseButtonReleased(MouseButton.Left))
        {
            if (DragAxis != Axis.None && InspectedObject != null) 
            {
                float currentX = (float)InspectedObject.Get("x").Number;
                float currentY = (float)InspectedObject.Get("y").Number;
                
                if (startDragX != currentX) Git.Commit(new ActionModifyProperty(InspectedObject, "x", startDragX, currentX));
                if (startDragY != currentY) Git.Commit(new ActionModifyProperty(InspectedObject, "y", startDragY, currentY));
            }
            DragAxis = Axis.None;
            ResizeAxis = Axis.None;
        }

        if (DragAxis != Axis.None && InspectedObject != null)
        {
            float rawX = mouse.X - dragOffset.X;
            float rawY = mouse.Y - dragOffset.Y;

            if (DragAxis == Axis.X || DragAxis == Axis.Both)
                InspectedObject["x"] = (float)Math.Floor(rawX / GridSize) * GridSize;
                
            if (DragAxis == Axis.Y || DragAxis == Axis.Both)
                InspectedObject["y"] = (float)Math.Floor(rawY / GridSize) * GridSize;
                
            return;
        }
        else if (ResizeAxis != Axis.None && InspectedObject != null)
        {
            float objX = (float)InspectedObject.Get("x").Number;
            float objY = (float)InspectedObject.Get("y").Number;
            float rawW = mouse.X - objX;
            float rawH = mouse.Y - objY;

            if (ResizeAxis == Axis.X || ResizeAxis == Axis.Both)
                InspectedObject["w"] = Math.Max(GridSize, (float)Math.Floor(rawW / GridSize) * GridSize);
                
            if (ResizeAxis == Axis.Y || ResizeAxis == Axis.Both)
                InspectedObject["h"] = Math.Max(GridSize, (float)Math.Floor(rawH / GridSize) * GridSize);
                
            return;
        }

        if (Raylib.IsMouseButtonPressed(MouseButton.Left))
        {
            if (CurrentTool == EditorTool.Paint)
            {
                float snapX = (float)Math.Floor(mouse.X / GridSize) * GridSize;
                float snapY = (float)Math.Floor(mouse.Y / GridSize) * GridSize;
                AddObjectToLevel(snapX, snapY);
            }
            else if (CurrentTool == EditorTool.Erase)
            {
                RemoveObjectFromLevel(mouse.X, mouse.Y);
            }
            else if (InspectedObject != null)
            {
                float objX = (float)InspectedObject.Get("x").Number;
                float objY = (float)InspectedObject.Get("y").Number;
                float objW = (float)(InspectedObject.Get("w").CastToNumber() ?? GridSize);
                float objH = (float)(InspectedObject.Get("h").CastToNumber() ?? GridSize);
                Vector2 center = new Vector2(objX + objW / 2, objY + objH / 2);

                if (CurrentTool == EditorTool.Move)
                {
                    Rectangle xHitbox = new Rectangle(center.X + 15, center.Y - 15, 45, 30);
                    Rectangle yHitbox = new Rectangle(center.X - 15, center.Y - 60, 30, 45);
                    Rectangle centerHitbox = new Rectangle(center.X - 10, center.Y - 10, 20, 20);

                    if (Raylib.CheckCollisionPointRec(mouse, xHitbox)) DragAxis = Axis.X;
                    else if (Raylib.CheckCollisionPointRec(mouse, yHitbox)) DragAxis = Axis.Y;
                    else if (Raylib.CheckCollisionPointRec(mouse, centerHitbox)) DragAxis = Axis.Both;

                    if (DragAxis != Axis.None)
                    {
                        dragOffset = new Vector2(mouse.X - objX, mouse.Y - objY);
                        startDragX = objX;
                        startDragY = objY;
                        return;
                    }
                }
                else if (CurrentTool == EditorTool.Resize)
                {
                    Rectangle xHitbox = new Rectangle(objX + objW - 5, center.Y - 20, 20, 40);
                    Rectangle yHitbox = new Rectangle(center.X - 20, objY + objH - 5, 40, 20);
                    Rectangle cornerHitbox = new Rectangle(objX + objW - 15, objY + objH - 15, 30, 30);

                    if (Raylib.CheckCollisionPointRec(mouse, cornerHitbox)) ResizeAxis = Axis.Both;
                    else if (Raylib.CheckCollisionPointRec(mouse, xHitbox)) ResizeAxis = Axis.X;
                    else if (Raylib.CheckCollisionPointRec(mouse, yHitbox)) ResizeAxis = Axis.Y;

                    if (ResizeAxis != Axis.None) return;
                }

                if (TrySelectObject(mouse.X, mouse.Y))
                {
                    if (CurrentTool == EditorTool.Inspect) 
                        ScriptManager.Lua.Call(ScriptManager.Lua.Globals["OpenInspector"]);
                }
                else
                {
                    InspectedObject = null;
                }
            }
            else if (!TrySelectObject(mouse.X, mouse.Y))
            {
                InspectedObject = null;
            }
        }
    }

    private void HandleMapSize(float df)
    {
        if (df != 0f)
        {
            if (MapSize > 0.001f && MapSize < 100f)
            {
                MapSize += df;
            }
            else if (MapSize < 0.001f)
            {
                MapSize = 0.002f;
            }
            else if (MapSize > 100f)
            {
                MapSize = 99f;
            }
            
        }
    }

    private bool TrySelectObject(float mouseX, float mouseY)
    {
        string world = LevelManager.CurrentWorld;
        string coord = $"{LevelManager.CurrentX},{LevelManager.CurrentY}";
        Table worldMap = ScriptManager.GetTable(world);
        var levelData = worldMap.Get(coord);
        if (levelData.IsNil()) return false;

        Table objectsList = levelData.Table.Get("Objects").Table;
        Vector2 mousePos = new Vector2(mouseX, mouseY);

        for (int i = objectsList.Length; i >= 1; i--)
        {
            var entry = objectsList.Get(i);
            if (entry.IsNil() || entry.Type != DataType.Table) continue;

            Table objData = entry.Table;
            float objX = (float)objData.Get("x").Number;
            float objY = (float)objData.Get("y").Number;
            float objW = (float)(objData.Get("w").CastToNumber() ?? GridSize);
            float objH = (float)(objData.Get("h").CastToNumber() ?? GridSize);

            if (Raylib.CheckCollisionPointRec(mousePos, new Rectangle(objX, objY, objW, objH)))
            {
                InspectedObject = objData;
                Console.WriteLine($"[EDITOR] Selected {objData.Get("type").String}");
                return true; 
            }
        }
        return false;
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
        newObj["script"] = "";

        if (CurrentBrushColor == null)
        {
            Table colorTable = new Table(ScriptManager.Lua);
            colorTable.Append(DynValue.NewNumber(100)); 
            colorTable.Append(DynValue.NewNumber(100)); 
            colorTable.Append(DynValue.NewNumber(100)); 
            colorTable.Append(DynValue.NewNumber(255)); 
            newObj["c"] = colorTable;
        }
        else
        {
            newObj["c"] = CurrentBrushColor;
        }

        Git.Commit(new ActionAddObject(world, coord, newObj));
    }

    private void RemoveObjectFromLevel(float mouseX, float mouseY)
    {
        string world = LevelManager.CurrentWorld;
        string coord = $"{LevelManager.CurrentX},{LevelManager.CurrentY}";
        Table worldMap = ScriptManager.GetTable(world);
        var levelData = worldMap.Get(coord);
        if (levelData.IsNil()) return;

        Table objectsList = levelData.Table.Get("Objects").Table;
        Vector2 mousePos = new Vector2(mouseX, mouseY);

        for (int i = objectsList.Length; i >= 1; i--)
        {
            var entry = objectsList.Get(i);
            if (entry.IsNil() || entry.Type != DataType.Table) continue;

            Table objData = entry.Table;
            float objX = (float)objData.Get("x").Number;
            float objY = (float)objData.Get("y").Number;
            float objW = (float)(objData.Get("w").CastToNumber() ?? GridSize);
            float objH = (float)(objData.Get("h").CastToNumber() ?? GridSize);

            Rectangle objRect = new Rectangle(objX, objY, objW, objH);

            if (Raylib.CheckCollisionPointRec(mousePos, objRect))
            {
                Git.Commit(new ActionRemoveObject(world, coord, objData, i));
                Console.WriteLine($"[EDITOR] Deleted object at index {i}");
                
                if (InspectedObject == objData) InspectedObject = null;
                break;
            }
        }
    }

    public void Draw()
    {
        Vector2 mouse = Raylib.GetMousePosition();
        
        if (mouse.X >= PanelWidth && CurrentTool == EditorTool.Paint && !IsDragging && !IsResizing)
        {
            float snapX = (float)Math.Floor(mouse.X / GridSize) * GridSize;
            float snapY = (float)Math.Floor(mouse.Y / GridSize) * GridSize;
            Raylib.DrawRectangleLines((int)snapX, (int)snapY, BrushWidth, BrushHeight, new Color(255, 255, 0, 150));
        }

        if (InspectedObject != null && CurrentTool != EditorTool.Paint)
        {
            float objX = (float)InspectedObject.Get("x").Number;
            float objY = (float)InspectedObject.Get("y").Number;
            float objW = (float)(InspectedObject.Get("w").CastToNumber() ?? GridSize);
            float objH = (float)(InspectedObject.Get("h").CastToNumber() ?? GridSize);

            Rectangle objRect = new Rectangle(objX, objY, objW, objH);

            Raylib.DrawRectangleLinesEx(objRect, 3, Color.Green);

            DrawGizmos(objRect);
        }
        if (CurrentMap == MapTool.Map) DrawMap();
        if (CurrentMap == MapTool.MiniMap) DrawMiniMap();
    }

    private void DrawMap()
    {
        Rectangle mapViewport = new Rectangle(150, 80, Raylib.GetScreenWidth() - 300, Raylib.GetScreenHeight() - 160);
        RenderWorldMatrix(mapViewport, gridRadius: (int)MapSize, showLabels: true);
    }

    private void DrawMiniMap()
    {
        Rectangle miniViewport = new Rectangle(Raylib.GetScreenWidth() - 240, 40, 200, 160);
        RenderWorldMatrix(miniViewport, gridRadius: 0, showLabels: false);
    }

    private void RenderWorldMatrix(Rectangle viewport, int gridRadius, bool showLabels)
    {
        Raylib.DrawRectangleRec(viewport, new Color(25, 25, 30, 240));
        Raylib.DrawRectangleLinesEx(viewport, 2, Color.Gray);
        
        Raylib.BeginScissorMode((int)viewport.X, (int)viewport.Y, (int)viewport.Width, (int)viewport.Height);

        int gridSizeCount = (gridRadius * 2) + 1;
        float roomWidth = (viewport.Width / gridSizeCount);
        float roomHeight = (viewport.Height / gridSizeCount);

        Vector2 viewCenter = new Vector2(viewport.X + viewport.Width / 2f, viewport.Y + viewport.Height / 2f);

        foreach (var room in renderMapCache.Rooms.Values)
        {
            if (Math.Abs(room.GridPos.X - LevelManager.CurrentX) > gridRadius || 
                Math.Abs(room.GridPos.Y - LevelManager.CurrentY) > gridRadius) continue;

            float offsetX = (room.GridPos.X - LevelManager.CurrentX) * roomWidth;
            float offsetY = -(room.GridPos.Y - LevelManager.CurrentY) * roomHeight;

            float roomX = viewCenter.X + offsetX - (roomWidth / 2f);
            float roomY = viewCenter.Y + offsetY - (roomHeight / 2f);
            Rectangle roomBounds = new Rectangle(roomX, roomY, roomWidth, roomHeight);

            bool isActive = (room.GridPos.X == LevelManager.CurrentX && room.GridPos.Y == LevelManager.CurrentY);
            Raylib.DrawRectangleRec(roomBounds, isActive ? new Color(45, 45, 60, 255) : new Color(30, 30, 35, 255));
            Raylib.DrawRectangleLinesEx(roomBounds, 1, isActive ? Color.Yellow : Color.DarkGray);

            float nativeRoomWidth = 800f;  
            float nativeRoomHeight = 600f; 

            foreach (Table objTable in room.LuaObjects)
            {
                float objX = (float)(objTable.Get("x").CastToNumber() ?? 0);
                float objY = (float)(objTable.Get("y").CastToNumber() ?? 0);
                float objW = (float)(objTable.Get("w").CastToNumber() ?? 50);
                float objH = (float)(objTable.Get("h").CastToNumber() ?? 50);

                float pctX = objX / nativeRoomWidth;
                float pctY = objY / nativeRoomHeight;
                float pctW = objW / nativeRoomWidth;
                float pctH = objH / nativeRoomHeight;

                int localX = (int)(roomBounds.X + (pctX * roomBounds.Width));
                int localY = (int)(roomBounds.Y + (pctY * roomBounds.Height));
                
                int localW = Math.Max(2, (int)(pctW * roomBounds.Width));
                int localH = Math.Max(2, (int)(pctH * roomBounds.Height));

                Color elementColor = Color.DarkGray; 
                Table cTable = objTable.Get("c").Table;
                if (cTable != null && cTable.Length >= 4)
                {
                    elementColor = new Color(
                        (byte)(cTable.Get(1).Number),
                        (byte)(cTable.Get(2).Number),
                        (byte)(cTable.Get(3).Number),
                        (byte)(cTable.Get(4).Number)
                    );
                }

                Raylib.DrawRectangle(localX, localY, localW, localH, elementColor);
            }

            if (showLabels)
            {
                Raylib.DrawText($"[{room.Coordinate}]", (int)roomBounds.X + 4, (int)roomBounds.Y + 4, 10, Color.LightGray);
            }
        }

        Raylib.EndScissorMode();
    }

    private void DrawGizmos(Rectangle rect)
    {
        Vector2 center = new Vector2(rect.X + rect.Width / 2, rect.Y + rect.Height / 2);
        Vector2 mouse = Raylib.GetMousePosition();

        if (CurrentTool == EditorTool.Move)
        {
            Rectangle xHitbox = new Rectangle(center.X + 15, center.Y - 15, 45, 30);
            Rectangle yHitbox = new Rectangle(center.X - 15, center.Y - 60, 30, 45);
            Rectangle centerHitbox = new Rectangle(center.X - 10, center.Y - 10, 20, 20);

            Color xCol = (DragAxis == Axis.X || Raylib.CheckCollisionPointRec(mouse, xHitbox)) ? Color.Yellow : Color.Red;
            Color yCol = (DragAxis == Axis.Y || Raylib.CheckCollisionPointRec(mouse, yHitbox)) ? Color.Yellow : Color.Green;
            Color cCol = (DragAxis == Axis.Both || Raylib.CheckCollisionPointRec(mouse, centerHitbox)) ? Color.Yellow : Color.SkyBlue;

            Raylib.DrawLineEx(center, new Vector2(center.X + 40, center.Y), 3, xCol);
            Raylib.DrawTriangle(
                new Vector2(center.X + 50, center.Y),
                new Vector2(center.X + 40, center.Y - 10),
                new Vector2(center.X + 40, center.Y + 10), xCol);

            Raylib.DrawLineEx(center, new Vector2(center.X, center.Y - 40), 3, yCol);
            Raylib.DrawTriangle(
                new Vector2(center.X, center.Y - 50),
                new Vector2(center.X - 10, center.Y - 40),
                new Vector2(center.X + 10, center.Y - 40), yCol);

            Raylib.DrawRectangleRec(centerHitbox, cCol);
        }
        else if (CurrentTool == EditorTool.Resize)
        {
            Rectangle xHitbox = new Rectangle(rect.X + rect.Width - 5, center.Y - 20, 20, 40);
            Rectangle yHitbox = new Rectangle(center.X - 20, rect.Y + rect.Height - 5, 40, 20);
            Rectangle cornerHitbox = new Rectangle(rect.X + rect.Width - 15, rect.Y + rect.Height - 15, 30, 30);

            Color xCol = (ResizeAxis == Axis.X || Raylib.CheckCollisionPointRec(mouse, xHitbox)) ? Color.Yellow : Color.Orange;
            Color yCol = (ResizeAxis == Axis.Y || Raylib.CheckCollisionPointRec(mouse, yHitbox)) ? Color.Yellow : Color.Orange;
            Color cCol = (ResizeAxis == Axis.Both || Raylib.CheckCollisionPointRec(mouse, cornerHitbox)) ? Color.Yellow : Color.Magenta;

            Vector2 rightEdge = new Vector2(rect.X + rect.Width, center.Y);
            Raylib.DrawLineEx(center, rightEdge, 3, xCol);
            Raylib.DrawLineEx(new Vector2(rightEdge.X, rightEdge.Y - 15), new Vector2(rightEdge.X, rightEdge.Y + 15), 5, xCol);

            Vector2 bottomEdge = new Vector2(center.X, rect.Y + rect.Height);
            Raylib.DrawLineEx(center, bottomEdge, 3, yCol);
            Raylib.DrawLineEx(new Vector2(bottomEdge.X - 15, bottomEdge.Y), new Vector2(bottomEdge.X + 15, bottomEdge.Y), 5, yCol);

            Raylib.DrawRectangleRec(cornerHitbox, cCol);
        }
    }
    public Table GetInspectedObject() => InspectedObject;
    public void SetInspectedBool(string key, bool val) => _SetInspectedBool(key, val);
    public string GetInspectedString(string key) => InspectedObject?.Get(key).String ?? "";
    public float GetInspectedNumber(string key) => (float)(InspectedObject?.Get(key).CastToNumber() ?? 0);
    public void SetInspectedString(string key, string val) => _SetInspectedString(key, val);
    public void SetInspectedNumber(string key, float val) => _SetInspectedNumber(key, val);

    private void _SetInspectedNumber(string key, float val) 
    { 
        if (InspectedObject != null) 
        {
            float oldVal = (float)(InspectedObject.Get(key).CastToNumber() ?? 0);
            if (oldVal != val)
                Git.Commit(new ActionModifyProperty(InspectedObject, key, oldVal, val));
        } 
    }

    private void _SetInspectedString(string key, string val) 
    { 
        if (InspectedObject != null) 
        {
            string oldVal = InspectedObject.Get(key).CastToString();
            
            if (oldVal != val)
                Git.Commit(new ActionModifyProperty(InspectedObject, key, oldVal, val));
        } 
    }

    private void _SetInspectedBool(string key, bool val) 
    { 
        if (InspectedObject != null) 
        {
            bool oldVal = InspectedObject.Get(key).CastToBool();
            if (oldVal != val)
                Git.Commit(new ActionModifyProperty(InspectedObject, key, oldVal, val));
        } 
    }

    public void InitializeEditor()
    {
        renderMapCache.RebuildCache(LevelManager.CurrentWorld);
    }

    public void RequestReload() 
    { 
        LevelManager.RequestWorldLoad(LevelManager.CurrentWorld); 
        renderMapCache.RebuildCache(LevelManager.CurrentWorld);
    }
}