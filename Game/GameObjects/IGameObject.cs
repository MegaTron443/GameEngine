using MoonSharp.Interpreter;
using Raylib_cs;
using System.Numerics;
public interface IGameObject
{
    Rectangle Rect { get; set; }
    void Draw();

    void OnCollide(Player player);
    
    bool IsSolid { get; }
    Table GetTable();
}

public interface IOneWayPassable
{
    bool IsOneWay { get; }
}

public interface IMovingObject
{
    Vector2 Velocity { get; }
}
public interface IDestructible
{
    bool IsActive { get; }
}

public interface IFriction
{
    float Friction { get; }
}

public interface IEntity : IGameObject, IDestructible, IMovingObject
{
    void TakeDamage(int amount);
}