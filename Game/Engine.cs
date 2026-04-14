using Raylib_cs;
using System.Numerics;
using MoonSharp.Interpreter;

public class Engine
{
    private Table defaultPlayerSettings;
    public Player player;
    public Player_Gui gui;
    public List<IGameObject> LevelGeometry = new List<IGameObject>();
    private Script lua;
    private Script Lvllua;
    private int currentX = 0;
    private int currentY = 0;
    private (int x, int y)? pendingLevelShift = null;
    private bool _needsReload = false;
    private FileSystemWatcher? _watcher;

    public Engine()
    {
        Raylib.InitWindow(800, 450, "C# + Lua Platformer");
        UserData.RegisterType<Button>();
        UserData.RegisterType<Player>();
        UserData.RegisterType<Engine>();
        UserData.RegisterType<SpecialPlatform>();
        lua = new Script();
        lua.DoFile("Settings.lua");
        defaultPlayerSettings = lua.Globals.Get("Player_Config").Table;
        Lvllua = new Script();
        Lvllua.DoFile("Levels.lua");

        Lvllua.Globals["Game"] = new Table(Lvllua);
        Lvllua.Globals.Get("Game").Table["ChangeLevel"] = (Action<int, int>)((x, y) => { pendingLevelShift = (x, y); });
        LoadLevel(0, 0);

        gui = new Player_Gui();

        player = new Player(lua);
        player.OnLevelShift += HandleLevelShift;
        player.OnHealthChange += gui.UpdateHealth;
        player.OnDeath += TeleportLimbo;
        player.OnCoinTotalChange += gui.UpdateCoins;
        player.Update(0.001f, LevelGeometry);
        player.Heal(0);
        player.OnPlatformChanged += (ply, platform) => {HandleSpecialPlatform(ply, platform);};
        Lvllua.Globals.Get("Game").Table["TeleportPlayer"] = (Action<int, int>)((x, y) => { player.Teleport(x, y); });
        InitWatcher();
    }

    public void LoadLevel(int x, int y)
    {
        LevelGeometry.Clear();

        string coord = $"{x},{y}";
        var worldTable = Lvllua.Globals.Get("WorldMap").Table;
        var levelData = worldTable.Get(coord).Table;

        if (levelData == null)
        {
            Console.WriteLine($"Error: Level {coord} not found in WorldMap!");
            TeleportLimbo();
            return;
        }
        var objectsTable = levelData.Get("Objects").Table;
        foreach (var objValue in objectsTable.Values)
        {
            if (objValue.Type != DataType.Table) continue;
            Table data = objValue.Table;
            string type = data.Get("type").String;

            switch (type)
            {
                case "platform":
                    LevelGeometry.Add(new Platform(data));
                    break;
                case "moving_platform":
                    LevelGeometry.Add(new MovingPlatform(data));
                    break;
                case "moveable_platform":
                    LevelGeometry.Add(new MoveablePlatform(data));
                    break;
                case "special_platform":
                    LevelGeometry.Add(new SpecialPlatform(data));
                    break;
                case "trap":
                    Trap newTrap = new Trap(data);
                    var dmgEntry = data.Get("damage");
                    if (dmgEntry.Type == DataType.Number)
                    {
                        newTrap.Damage = (int)dmgEntry.Number;
                    }
                    LevelGeometry.Add(newTrap);
                    break;
                case "button":
                    LevelGeometry.Add(new Button(data));
                    break;
                case "coin":
                    var collected = data.Get("collected");
                    if (collected.Type == DataType.Boolean && collected.Boolean) 
                    {
                        continue;
                    }
                    var coin = new Coin(data);
                    coin.OnCoinChange += (amount) => {player.AddCoins(amount);};
                    LevelGeometry.Add(coin);
                    break;
                case "winflag":
                    LevelGeometry.Add(new WinFlag(data));
                    break;
                default:
                    Console.WriteLine($"Unknown object type: {type}");
                    break;
            }
        }

        Console.WriteLine($"Loaded level {coord}: {levelData.Get("Name").String}");
    }

    private void HandleLevelShift(int xOff, int yOff)
    {
        currentX += xOff;
        currentY += yOff;
        LoadLevel(currentX, currentY);
        player.Bounds.X = player.Position.X;
        player.Bounds.Y = player.Position.Y;
        player.Velocity = Vector2.Zero; 
    }

    private void TeleportLimbo()
    {
        currentX = 999;
        currentY = 999;
        LoadLevel(currentX, currentY);
        player.Bounds.X = player.Position.X;
        player.Bounds.Y = player.Position.Y;
        player.Velocity = Vector2.Zero; 
    }

    public void Update()
    {
        if (_needsReload)
        {
            PerformHotReload();
            _needsReload = false;
        }
        float dt = Raylib.GetFrameTime();
        foreach (var obj in LevelGeometry)
        {
            if (obj is MovingPlatform p) p.Update(dt);
            if (obj is MoveablePlatform mp) 
            {
                mp.Update(dt, LevelGeometry, player);
                mp.CheckScreenExit(Raylib.GetScreenWidth(), Raylib.GetScreenHeight(), (box, xOff, yOff) =>
                {
                    TransferObjectBetweenLevels(box, xOff, yOff);
                });
            }

            if (obj is Button b) b.Update(dt, player);
        }
        player.Update(dt, LevelGeometry);
        if (pendingLevelShift.HasValue)
        {
            var target = pendingLevelShift.Value;
            currentX = target.x;
            currentY = target.y;
            LoadLevel(currentX, currentY);
            pendingLevelShift = null;
        }
        LevelGeometry.RemoveAll(obj => obj is IDestructible { IsActive: false });
    }

    private void TransferObjectBetweenLevels(MoveablePlatform box, int xOff, int yOff)
    {
        int sw = Raylib.GetScreenWidth();
        int sh = Raylib.GetScreenHeight();

        string nextCoord = $"{currentX + xOff},{currentY + yOff}";
        var world = Lvllua.Globals.Get("WorldMap").Table;
        var nextLevelVal = world.Get(nextCoord);

        if (nextLevelVal.IsNil()) return;

        float buffer = 60f; // Padding so the box isn't touching the edge
        float targetX = box.Rect.X;
        float targetY = box.Rect.Y;

        // Horizontal logic
        if (xOff == 1)       targetX = buffer;
        else if (xOff == -1) targetX = sw - box.Rect.Width - buffer;
        
        // Vertical logic
        if (yOff == 1)       targetY = buffer;
        else if (yOff == -1) targetY = sh - box.Rect.Height - buffer;

        box.Teleport(targetX, targetY);

        Table? boxData = PopObjectFromLua(box);
        if (boxData != null)
        {
            var nextObjects = nextLevelVal.Table.Get("Objects").Table;
            nextObjects.Append(MoonSharp.Interpreter.DynValue.NewTable(boxData));
            
            box.IsActive = false; 
            Console.WriteLine($"Box moved to {nextCoord} at {targetX},{targetY}");
        }
    }

    private Table? PopObjectFromLua(MoveablePlatform box)
    {
        string currentCoord = $"{currentX},{currentY}";
        var world = Lvllua.Globals.Get("WorldMap").Table;
        var levelEntry = world.Get(currentCoord);
        
        if (levelEntry.IsNil()) return null;

        var objectsTable = levelEntry.Table.Get("Objects").Table;

        for (int i = 1; i <= objectsTable.Length; i++)
        {
            var entry = objectsTable.Get(i);
            if (entry.IsNil() || entry.Type != DataType.Table) continue;

            Table data = entry.Table;

            string luaType = data.Get("type").String;
            if (luaType != "moveable_platform") continue; 

            float luaX = (float)data.Get("x").Number;
            float luaY = (float)data.Get("y").Number;

            if (Math.Abs(luaX - box.Rect.X) < 100f && Math.Abs(luaY - box.Rect.Y) < 100f)
            {
                Table copy = new Table(Lvllua);
                foreach (var kvp in data.Pairs) copy.Set(kvp.Key, kvp.Value);
                
                Lvllua.DoString($"table.remove(WorldMap['{currentCoord}'].Objects, {i})");
                return copy;
            }
        }
        return null;
    }

    private void PerformHotReload()
    {   
        try 
        {
            System.Threading.Thread.Sleep(50); 
            Lvllua.DoFile("Levels.lua");

            LoadLevel(currentX, currentY);
        
            Console.WriteLine($"Hot Reload Successful! Re-synchronized Level {currentX},{currentY}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Reload Error: " + ex.Message);
        }
    }

    private void HandleSpecialPlatform(Player ply, IGameObject platform) 
    {
        if (platform is not SpecialPlatform)
        {
            RestorePlayerDefaults(ply);
            return;
        }

        if (platform is SpecialPlatform sp)
        {
            DynValue res = Lvllua.Call(sp.OnClickAction, ply, sp.GetTable());
            
            if (res.Type == DataType.Table)
            {
                if (res.Table.Get("JumpForce").Type != DataType.Nil)
                    ply.ChangeJump((float)res.Table.Get("JumpForce").Number);
                
                if (res.Table.Get("Speed").Type != DataType.Nil)
                    ply.ChangeSpeed((float)res.Table.Get("Speed").Number);
            }
        }
    }

    private void RestorePlayerDefaults(Player ply)
    {
        if (defaultPlayerSettings != null)
        {
            ply.ChangeJump((int)defaultPlayerSettings.Get("JumpForce").Number);
            ply.ChangeSpeed((float)defaultPlayerSettings.Get("Speed").Number);
        }
    }
    public void InitWatcher()   
    {
        _watcher = new FileSystemWatcher("./");
        _watcher.Filter = "Levels.lua";
        _watcher.NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName;
        _watcher.Changed += (s, e) => { _needsReload = true; };
        _watcher.EnableRaisingEvents = true;
    }

    public void Draw() {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.SkyBlue);

        foreach (var plat in LevelGeometry) plat.Draw();
        player.Draw();
        gui.Draw();
        Raylib.EndDrawing();
    }
}