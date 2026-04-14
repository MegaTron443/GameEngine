using Raylib_cs;
using MoonSharp.Interpreter;
using System.Numerics;

public class MoveablePlatform : Platform, IDestructible, IMovingObject
{
    private Table selfTable;
    
    public Vector2 velocity; 
    
    private Vector2 trueVelocity; 
    
    private float friction = 0.9f;
    private bool isBeingPushedByWall = false;
    public bool IsActive { get; set; } = true;

    public MoveablePlatform(Table table) : base(table) 
    {
        selfTable = table;
    }

    public Vector2 Velocity => trueVelocity; 

    public override void OnCollide(Player player)
    {
        if (isBeingPushedByWall) return;

        bool isSideCollision = (player.Position.Y + player.Bounds.Height - 5) > Rect.Y;
        if (isSideCollision && Math.Abs(player.Velocity.X) > 0.1f)
        {
            bool pushingRight = player.Velocity.X > 0 && player.Position.X < Rect.X;
            bool pushingLeft = player.Velocity.X < 0 && player.Position.X > Rect.X;

            if (pushingRight || pushingLeft)
            {
                this.velocity.X = player.Velocity.X * 0.6f;
            }
        }
    }

    public void Update(float dt, List<IGameObject> objects, Player player)
    {
        float safedt = Math.Min(dt, 0.033f);
        bool isGrounded = false;
        isBeingPushedByWall = false;

        Vector2 startPos = new Vector2(this.Rect.X, this.Rect.Y);

        velocity.Y += 800f * safedt;

        Vector2 displacement = velocity * safedt;

        Rectangle nextX = this.Rect;
        nextX.X += displacement.X;

        foreach (var obj in objects)
        {
            if (obj == this || obj == player || !obj.IsSolid) continue;
            
            Rectangle sensorX = nextX;
            sensorX.Y += 2f;
            sensorX.Height -= 4f;

            if (Raylib.CheckCollisionRecs(sensorX, obj.Rect))
            {
                if (obj is IMovingObject) isBeingPushedByWall = true;

                if (displacement.X > 0) nextX.X = obj.Rect.X - this.Rect.Width;
                else if (displacement.X < 0) nextX.X = obj.Rect.X + obj.Rect.Width;
                else 
                {
                    if (this.Rect.X + this.Rect.Width / 2 < obj.Rect.X + obj.Rect.Width / 2)
                        nextX.X = obj.Rect.X - this.Rect.Width;
                    else
                        nextX.X = obj.Rect.X + obj.Rect.Width;
                }
                
                velocity.X = 0;
                break;
            }
        }
        this.Rect = nextX;

        Rectangle nextY = this.Rect;
        nextY.Y += displacement.Y;

        foreach (var obj in objects)
        {
            if (obj == this || obj == player) continue; 
            bool isOneWay = obj is IOneWayPassable { IsOneWay: true };

            if (obj.IsSolid || (isOneWay && velocity.Y > 0))
            {
                if (Raylib.CheckCollisionRecs(nextY, obj.Rect))
                {
                    if (velocity.Y > 0) 
                    {
                        nextY.Y = obj.Rect.Y - this.Rect.Height;
                        isGrounded = true; 
                    }
                    else if (obj.IsSolid) 
                    {
                        nextY.Y = obj.Rect.Y + obj.Rect.Height;
                    }
                    velocity.Y = 0;
                    break;
                }
            }
        }
        this.Rect = nextY;

        if (isGrounded)
        {
            velocity.X *= (1.0f - friction * safedt);
        }

        trueVelocity = new Vector2(
            (this.Rect.X - startPos.X) / safedt,
            (this.Rect.Y - startPos.Y) / safedt
        );

        SyncLuaState();
    }

    private void SyncLuaState()
    {
        selfTable.Set("x", DynValue.NewNumber(Rect.X));
        selfTable.Set("y", DynValue.NewNumber(Rect.Y));
    }

    public void CheckScreenExit(int screenWidth, int screenHeight, Action<MoveablePlatform, int, int> onExit)
    {
        int shiftX = 0;
        int shiftY = 0;
        float padding = 0f;

        if (this.Rect.X + this.Rect.Width < -padding) shiftX = -1;
        else if (this.Rect.X > screenWidth + padding) shiftX = 1;

        if (this.Rect.Y + this.Rect.Height < -padding) shiftY = 1;
        else if (this.Rect.Y > screenHeight + padding) shiftY = -1;

        if (shiftX != 0 || shiftY != 0)
        {
            onExit?.Invoke(this, shiftX, shiftY);
        }
    }

    public void Teleport(float newX, float newY)
    {
        this.Rect = new Rectangle(newX, newY, this.Rect.Width, this.Rect.Height);
        this.velocity = Vector2.Zero;
        SyncLuaState();
    }
}