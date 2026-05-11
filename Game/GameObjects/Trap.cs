using Raylib_cs;
using MoonSharp.Interpreter;
public class Trap : IGameObject
{
    public Rectangle Rect {get; set;}
    public Color Color;
    public bool IsSolid => false;
    public int Damage = 1;
    private Table _luaTable;
    public Table GetTable() => _luaTable;

    public Trap(Table table)
    {
        _luaTable = table;
        Rect = new Rectangle(
            (float)table.Get("x").Number, 
            (float)table.Get("y").Number,
            (float)table.Get("w").Number,
            (float)table.Get("h").Number
            );
        
        Color = GetLuaColor(table.Get("c").Table);
    }

    public void Draw() => Raylib.DrawRectangleRec(Rect, Color);
    public void OnCollide(Player player)
    {
        player.TakeDamage(Damage);
        ScriptRunner.Run(GetTable(), player);
    }
    public static Color GetLuaColor(Table t) 
    {
        return new Color((byte)t.Get(1).Number, (byte)t.Get(2).Number, (byte)t.Get(3).Number, (byte)t.Get(4).Number);
    }
}