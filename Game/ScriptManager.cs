using MoonSharp.Interpreter;
using Raylib_cs;
using System;
using System.IO;

public static class ScriptManager
{
    public static Script Lua { get; private set; }

    public static void Initialize(Engine engine)
    {

        Lua = new Script();

        UserData.RegisterType<Player>();
        UserData.RegisterType<Button>();
        UserData.RegisterType<Enemy>();
        UserData.RegisterType<SpecialPlatform>();
        UserData.RegisterType<MoveablePlatform>();
        UserData.RegisterType<Coin>();
        UserData.RegisterType<Trap>();
        UserData.RegisterType<WinFlag>();
        UserData.RegisterType(typeof(GameAPI));
        UserData.RegisterType<LevelEditor>();
        UserData.RegisterType(typeof(GUIHandler));
        UserData.RegisterType<EditorGitManager>();
        UserData.RegisterType<GitNode>();
        UserData.RegisterType<IEditorAction>();

        Lua.Globals["GUI"] = typeof(GUIHandler);
        Lua.Globals["EditorAPI"] = engine.Editor;

        Table gameTable = new Table(Lua);
        gameTable["ChangeLevel"] = (Action<int, int>)((x, y) => { 
            engine.pendingLevelShift = (x, y); 
        });
        gameTable["TeleportPlayer"] = (Action<float, float>)((x, y) => {
            engine.player.Position = new System.Numerics.Vector2(x, y);
        });

        gameTable["ChangeState"] = (Action<string>)((stateStr) => {
            if (Enum.TryParse(stateStr, out GameState newState)) {
                engine.ChangeState(newState);
            }
        });
        gameTable["QuitGame"] = (Action)(() => { Environment.Exit(0); });
        
        Lua.Globals["Game"] = gameTable;
        Lua.Globals["GameAPI"] = typeof(GameAPI);
        Lua.Globals["Git"] = engine.Editor.Git;

        gameTable["ChangeWorld"] = (Action<string>)LevelManager.RequestWorldLoad;
        gameTable["ChangeRoomShift"] = (Action<int, int>)LevelManager.RequestRoomShift;
        
        gameTable["OpenWindow"] = (Action<string>)GUIHandler.OpenWindow;
        gameTable["SetTextBoxText"] = (Action<string, string>)GUIHandler.SetTextBoxText;
        gameTable["SetSliderValue"] = (Action<string, float>)GUIHandler.SetSliderValue;

        gameTable["ScreenWidth"] = (Func<int>)(() => Raylib.GetScreenWidth());
        gameTable["ScreenHeight"] = (Func<int>)(() => Raylib.GetScreenHeight());
        
        
        string initPath = "Game/InitScript.lua"; 
        LoadFile(initPath);
    }

    public static void LoadFile(string path)
    {
        if (File.Exists(path))
        {
            try 
            { 
                Lua.DoFile(path); 
                Console.WriteLine($"[ScriptManager] Loaded: {path}");
            }
            catch (ScriptRuntimeException ex) 
            { 
                Console.WriteLine($"[LUA ERROR] {ex.DecoratedMessage}"); 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SYSTEM ERROR] Loading {path}: {ex.Message}");
            }
        }
        else 
        { 
            Console.WriteLine($"[CRITICAL] File not found: {Path.GetFullPath(path)}"); 
        }
    }

    public static Table GetTable(string tableName)
    {
        var val = Lua.Globals.Get(tableName);
        if (val.Type == DataType.Table)
        {
            return val.Table;
        }

        Console.WriteLine($"[ScriptManager] Error: Global '{tableName}' is missing or not a table.");
        return null;
    }
}