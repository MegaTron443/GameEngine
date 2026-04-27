using Raylib_cs;
using System.Numerics;

public class Projectile : IGameObject, IMovingObject, IDestructible
{
    public Rectangle Rect { get; set; }
    public Vector2 Velocity { get; set; }
    public bool IsSolid => false;
    public bool IsActive { get; set; } = true;
    public Color Color;
    public int Damage = 1;

    public Projectile(float x, float y, float vx, float vy, Color color)
    {
        Rect = new Rectangle(x, y, 10, 10);
        Velocity = new Vector2(vx, vy);
        Color = color;
    }

    public void Update(float dt, List<IGameObject> objects)
    {
        Rectangle next = Rect;
        next.X += Velocity.X * dt;
        next.Y += Velocity.Y * dt;

        foreach (var obj in objects)
        {
            if (obj.IsSolid && Raylib.CheckCollisionRecs(next, obj.Rect))
            {
                IsActive = false;
                return;
            }
        }

        Rect = next;
    }

    public void OnCollide(Player player)
    {
        if (!IsActive) return;
        player.TakeDamage(Damage);
        IsActive = false;
    }

    public void Draw() => Raylib.DrawRectangleRec(Rect, Color);

}