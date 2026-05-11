using Raylib_cs;
using MoonSharp.Interpreter;

public class Platform : IGameObject, IOneWayPassable
{
    public Rectangle Rect {get; set; }
    public Color Color;
    public bool IsSolid { get; set; }
    public bool IsOneWay { get; set; }
    private Table _luaTable;
    public Table GetTable() => _luaTable;
    public Platform(Table table)
    {
        _luaTable = table;
        Rect = new Rectangle(
            (float)table.Get("x").Number, 
            (float)table.Get("y").Number,
            (float)table.Get("w").Number,
            (float)table.Get("h").Number
            );
        
        Color = GetLuaColor(table.Get("c").Table);
        IsOneWay = table.Get("isOneWay").Boolean;
        IsSolid = true;
        if (IsOneWay) IsSolid = false;
    }

    public void Draw() => Raylib.DrawRectangleRec(Rect, Color);
    
    public virtual void OnCollide(Player player) {}
    
    public static Color GetLuaColor(Table t) 
    {
        return new Color((byte)t.Get(1).Number, (byte)t.Get(2).Number, (byte)t.Get(3).Number, (byte)t.Get(4).Number);
    }
}