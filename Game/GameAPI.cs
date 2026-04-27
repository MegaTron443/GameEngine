using MoonSharp.Interpreter;
using System.Collections.Generic;
using Raylib_cs;

[MoonSharpUserData]
public static class GameAPI
{
    public static List<IGameObject> PendingSpawns = new List<IGameObject>();

    public static void SpawnProjectile(float x, float y, float vx, float vy)
    {
        PendingSpawns.Add(new Projectile(x, y, vx, vy, Color.Orange));
    }

    public static void SpawnProjectile(Enemy spawner, float vx, float vy)
    {
        float startX = spawner.Rect.X + (spawner.Rect.Width / 2) - 5;
        float startY = spawner.Rect.Y + (spawner.Rect.Height / 2) - 5;
        
        PendingSpawns.Add(new Projectile(startX, startY, vx, vy, Color.Orange));
    }

    public static void SpawnProjectile(Table config)
    {
        float x = (float)(config.Get("x").CastToNumber() ?? 0);
        float y = (float)(config.Get("y").CastToNumber() ?? 0);
        float vx = (float)(config.Get("vx").CastToNumber() ?? 0);
        float vy = (float)(config.Get("vy").CastToNumber() ?? 0);
        
        PendingSpawns.Add(new Projectile(x, y, vx, vy, Color.Orange));
    }
    /// TODO: Fix everyshit, make API, make it work, make it good, make it fast, make it clean, make it pretty,
    /// make it perfect, make it everything I want and more
}