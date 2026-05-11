using MoonSharp.Interpreter;
using Raylib_cs;

public class WinFlag : IGameObject
{
    public Rectangle Rect { get; set; }
    public Color Color = Color.Red;
    public bool IsSolid => false;

    public delegate void WinHandler();
    public event WinHandler? OnPlayerWin;

    private Table _luaTable;
    
    public Table GetTable() => _luaTable;

    public WinFlag(Table table)
    {
        _luaTable = table;
        
        Rect = new Rectangle(
            (float)table.Get("x").Number, 
            (float)table.Get("y").Number,
            (float)table.Get("w").Number,
            (float)table.Get("h").Number
        );
    }

    public void Draw() => Raylib.DrawRectangleRec(Rect, Color);

    public void OnCollide(Player player)
    {
        OnPlayerWin?.Invoke();
        ScriptRunner.Run(_luaTable, player);
    }
}