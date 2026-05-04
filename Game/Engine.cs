using Raylib_cs;
using System.Numerics;
using MoonSharp.Interpreter;

public class Engine
{
    public GameState CurrentState { get; private set; } = GameState.GUI_Only;
    public Table PlayerConfig { get; private set; }
    public LevelEditor Editor = new LevelEditor();
    private Table defaultPlayerSettings;
    public Player player;
    public Player_Gui player_gui;
    public GUIHandler  guiHandler = new GUIHandler();
    public List<IGameObject> LevelGeometry = new List<IGameObject>();

    public string CurrentLevel = "WorldMap"; 

    public int CurrentX { get; private set; } = 0;
    public int CurrentY { get; private set; } = 0;
    private const int sw = 800;
    private const int sh = 450;

    public string? PendingLevel = null;
    public (int x, int y)? pendingLevelShift = null;
    
    private bool _needsReload = false;
    private FileSystemWatcher? _watcher;

    private const float FIXED_DT = 1.0f / 60.0f;
    private float _accumulator = 0.0f;

    public Engine()
    {
        Raylib.InitWindow(sw, sh, "C# + Lua Platformer");
        
        ScriptManager.Initialize(this);

        LevelManager.OnWorldLoadRequested += (worldName) => { PendingLevel = worldName; };
        
        LevelManager.OnRoomShiftRequested += (x, y) => { pendingLevelShift = (x, y); };

        PlayerConfig = ScriptManager.GetTable("Player_Config");
        defaultPlayerSettings = ScriptManager.GetTable("Player_Config");

        player = new Player(PlayerConfig);

        player_gui = new Player_Gui();
        player.OnLevelShift += HandleLevelShift;
        player.OnHealthChange += player_gui.UpdateHealth;
        player.OnDeath += TeleportLimbo;
        player.OnCoinTotalChange += player_gui.UpdateCoins;
        player.OnPlatformChanged += HandleSpecialPlatform;
        
        player.Heal(0);
        guiHandler.LoadScreen(ScriptManager.GetTable("MainMenuUI"));
        InitWatcher();
    }

    public void LoadLevel(int x, int y)
    {
        LevelGeometry.Clear();

        LevelManager.CurrentX = x;
        LevelManager.CurrentY = y;

        string coord = $"{x},{y}";

        var worldTable = ScriptManager.GetTable(CurrentLevel);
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
                    if (collected.Type == DataType.Boolean && collected.Boolean) continue;
                    
                    var coin = new Coin(data);
                    coin.OnCoinChange += (amount) => { player.AddCoins(amount); };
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
        int newX = LevelManager.CurrentX + xOff;
        int newY = LevelManager.CurrentY + yOff;
        
        LoadLevel(newX, newY);
        
        player.Bounds.X = player.Position.X;
        player.Bounds.Y = player.Position.Y;
        player.Velocity = Vector2.Zero;
    }

    private void TeleportLimbo()
    {
        CurrentX = 999;
        CurrentY = 999;
        LoadLevel(CurrentX, CurrentY);
        player.Bounds.X = player.Position.X;
        player.Bounds.Y = player.Position.Y;
        player.Velocity = Vector2.Zero; 
    }

    public void Update()
    {
        if (CurrentState == GameState.GUI_Only)
        {
            guiHandler.Update();
            return;
        }

        if (_needsReload)
        {
            PerformHotReload();
            _needsReload = false;
        }

        if (PendingLevel != null)
        {
            LoadLevel(CurrentX, CurrentY);
            PendingLevel = null;
        }

        if (CurrentState == GameState.Editor)
        {
            guiHandler.Update();
            Editor.Update();
        }

        if (CurrentState == GameState.Playing)
        {
            InputBuffer.PollVisualFrame();

            float frameTime = Raylib.GetFrameTime();
            if (frameTime > 0.25f) frameTime = 0.25f;

            _accumulator += frameTime;

            while (_accumulator >= FIXED_DT)
            {
                FixedUpdate(FIXED_DT);
                
                InputBuffer.Consume(); 
                
                _accumulator -= FIXED_DT;
            }
        }
        
    }

    // Runs exactly 60 times a second, guaranteeing stable physics
    private void FixedUpdate(float dt)
    {

        foreach (var obj in LevelGeometry)
        {
            if (obj is IUpdateable o) 
            {
                o.Update(dt, player, LevelGeometry);
            }
            if (obj is MoveablePlatform box)
            {
                box.CheckScreenExit(sw, sh, (box, xOff, yOff) => TransferObjectBetweenLevels(box, xOff, yOff));
            }
        }

        player.Update(dt, LevelGeometry);
        
        if (GameAPI.PendingSpawns.Count > 0)
        {
            LevelGeometry.AddRange(GameAPI.PendingSpawns);
            GameAPI.PendingSpawns.Clear();
        }

        if (pendingLevelShift.HasValue)
        {
            var target = pendingLevelShift.Value;
            CurrentX = target.x;
            CurrentY = target.y;
            LoadLevel(CurrentX, CurrentY);
            pendingLevelShift = null;
        }
        
        LevelGeometry.RemoveAll(obj => obj is IDestructible { IsActive: false });
    }

    private void TransferObjectBetweenLevels(MoveablePlatform box, int xOff, int yOff)
    {
        int sw = Raylib.GetScreenWidth();
        int sh = Raylib.GetScreenHeight();

        string nextCoord = $"{CurrentX + xOff},{CurrentY + yOff}";
        var world = ScriptManager.GetTable(CurrentLevel);
        var nextLevelVal = world.Get(nextCoord);

        if (nextLevelVal.IsNil()) return;

        float buffer = 60f;
        float targetX = box.Rect.X;
        float targetY = box.Rect.Y;

        if (xOff == 1)       targetX = buffer;
        else if (xOff == -1) targetX = sw - box.Rect.Width - buffer;
        
        if (yOff == 1)       targetY = buffer;
        else if (yOff == -1) targetY = sh - box.Rect.Height - buffer;

        box.Teleport(targetX, targetY);

        Table? boxData = PopObjectFromLua(box);
        if (boxData != null)
        {
            var nextObjects = nextLevelVal.Table.Get("Objects").Table;
            nextObjects.Append(DynValue.NewTable(boxData));
            
            box.IsActive = false; 
            Console.WriteLine($"Box moved to {nextCoord} at {targetX},{targetY}");
        }
    }

    private Table? PopObjectFromLua(MoveablePlatform box)
    {
        string currentCoord = $"{CurrentX},{CurrentY}";
        var world = ScriptManager.GetTable(CurrentLevel);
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
                Table copy = new Table(ScriptManager.Lua);
                foreach (var kvp in data.Pairs) copy.Set(kvp.Key, kvp.Value);
                
                ScriptManager.Lua.DoString($"table.remove({CurrentLevel}['{currentCoord}'].Objects, {i})");
                return copy;
            }
        }
        return null;
    }

    private void PerformHotReload()
    {   
        try 
        {
            Thread.Sleep(50); 

            ScriptManager.LoadFile("Game/LuaData/Levels.lua");

            LoadLevel(CurrentX, CurrentY);
        
            Console.WriteLine($"Hot Reload Successful! Levels Re-synchronized.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Reload Error: " + ex.Message);
        }
    }

    private void HandleSpecialPlatform(Player ply, IGameObject platform) 
    {
        if (platform is not SpecialPlatform sp)
        {
            RestorePlayerDefaults(ply);
            return;
        }

        DynValue res = ScriptManager.Lua.Call(sp.OnClickAction, ply, sp.GetTable());
        
        if (res.Type == DataType.Table)
        {
            if (res.Table.Get("JumpForce").Type != DataType.Nil)
                ply.ChangeJump((float)res.Table.Get("JumpForce").Number);
            
            if (res.Table.Get("Speed").Type != DataType.Nil)
                ply.ChangeSpeed((float)res.Table.Get("Speed").Number);
        }
    }

    public void ChangeState(GameState newState)
    {
        CurrentState = newState;
        Console.WriteLine($"Game state changed to: {CurrentState}");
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
        string path = Path.Combine("Game/LuaData");

        if (!Directory.Exists(path))
        {
            Console.WriteLine($"[Watcher Error] Directory not found: {path}");
            return;
        }

        _watcher = new FileSystemWatcher(path);
        _watcher.Filter = "*.lua";
        
        _watcher.NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName;

        _watcher.Changed += (s, e) => { 
            _needsReload = true; 
            Console.WriteLine($"File change detected: {e.Name}");
        };

        _watcher.EnableRaisingEvents = true;
    }

    public void Draw() {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.SkyBlue);

        if (CurrentState == GameState.GUI_Only)
        {   
            guiHandler.Draw();
        }
        else if (CurrentState == GameState.Playing)
        {
            foreach (var plat in LevelGeometry) plat.Draw();
            player.Draw();
            player_gui.Draw();

        }
        else if (CurrentState == GameState.Editor)
        {
            foreach (var plat in LevelGeometry) plat.Draw();
            guiHandler.Draw();
            Editor.Draw();
        }

        if(Raylib.IsKeyPressed(KeyboardKey.F1))
        {
            guiHandler.LoadScreenByName("MainMenuUI");
            ChangeState(GameState.GUI_Only);
        }
        Raylib.EndDrawing();
    }
}