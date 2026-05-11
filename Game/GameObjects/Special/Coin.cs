using MoonSharp.Interpreter;
using Raylib_cs;

public class Coin : IGameObject, IDestructible
{
    private Table _selfTable;
    public Rectangle Rect {get; set;}
    public Color Color = Color.Gold;
    public bool IsSolid => false;
    public int Amount;
    public delegate void CoinHandler(int amount);
    public event CoinHandler? OnCoinChange;
    public bool IsActive {get; set;} = true;
    private Table _luaTable; 
    public Table GetTable() => _luaTable;
    public Coin(Table table)
    {
        _luaTable = table;
        _selfTable = table;
        Rect = new Rectangle(
            (float)table.Get("x").Number, 
            (float)table.Get("y").Number,
            (float)table.Get("w").Number,
            (float)table.Get("h").Number
            );
        Amount = (int)table.Get("amount").Number;
    }

    public void Draw() => Raylib.DrawRectangleRec(Rect, Color);
    public void OnCollide(Player player) {
        if (!IsActive) return;
        _selfTable.Set("collected", DynValue.NewBoolean(true)); 
        OnCoinChange?.Invoke(Amount);
        IsActive = false;
        ScriptRunner.Run(GetTable(), player);
    }

}