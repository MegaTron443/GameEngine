using System.Numerics;
using MoonSharp.Interpreter;
using Raylib_cs;
public class Enemy : IEntity
{
    public Rectangle Rect { get; set; }
    public Vector2 Velocity { get; set; }
    
    public bool IsSolid {get; set;}
    public bool IsActive { get; set; } = true;
    
    private Table luaTable;
    public Table GetTable() => luaTable;
    private int health;

    public Enemy(Table table)
    {
        luaTable = table;
        Rect = new Rectangle(
            (float)table.Get("x").Number, 
            (float)table.Get("y").Number,
            (float)table.Get("w").Number,
            (float)table.Get("h").Number
        );
        
        IsSolid = table.Get("isSolid").Boolean;
        health = (int)(table.Get("hp").CastToNumber() ?? 3); 

        var initFunc = luaTable.Get("OnInit");
        if (initFunc.Type == DataType.Function)
            initFunc.Function.Call(luaTable, this);
    }

    public void Update(float dt, List<IGameObject> objects, Player player)
    {
        var updateFunc = luaTable.Get("OnUpdate");
        if (updateFunc.Type == DataType.Function)
            updateFunc.Function.Call(luaTable, this, dt, player);
        
        Rectangle r = Rect;
        r.X += Velocity.X * dt;
        r.Y += Velocity.Y * dt;
        Rect = r;
        
        luaTable.Set("x", DynValue.NewNumber(Rect.X));
        luaTable.Set("y", DynValue.NewNumber(Rect.Y));
    }

    public void OnCollide(Player player)
    {
        bool isStomp = false;
        float playerBottom = player.Position.Y + player.Bounds.Height;
        float enemyTop = this.Rect.Y;

        if (player.Velocity.Y > 0 && playerBottom >= enemyTop && playerBottom <= enemyTop + (this.Rect.Height / 2))
        {
            isStomp = true;
            player.Velocity.Y = -400f;
        }

        var collideFunc = luaTable.Get("OnCollide");
        if (collideFunc.Type == DataType.Function)
            collideFunc.Function.Call(luaTable, this, player, isStomp);
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        
        if (health <= 0)
        {
            IsActive = false;

            var deathFunc = luaTable.Get("OnDeath");
            if (deathFunc.Type == DataType.Function)
                deathFunc.Function.Call(luaTable, this);
        }
    }

    public void Draw()
    {
        var drawFunc = luaTable.Get("OnDraw");
        if (drawFunc.Type == DataType.Function)
            drawFunc.Function.Call(luaTable, this);
        else
            Raylib.DrawRectangleRec(Rect, Color.Red);
    }
}