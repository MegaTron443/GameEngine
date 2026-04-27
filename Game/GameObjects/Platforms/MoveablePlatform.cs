using Raylib_cs;
using MoonSharp.Interpreter;
using System.Numerics;

public class MoveablePlatform : Platform, IDestructible, IMovingObject, IUpdateable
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

    public void Update(float dt, Player player, List<IGameObject> objects)
    {
        bool isGrounded = false;
        isBeingPushedByWall = false;

        Vector2 startPos = new Vector2(this.Rect.X, this.Rect.Y);

        velocity.Y += 800f * dt;
        Vector2 displacement = velocity * dt;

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
                float boxCenter = this.Rect.X + (this.Rect.Width / 2f);
                float wallCenter = obj.Rect.X + (obj.Rect.Width / 2f);

                if (boxCenter < wallCenter)
                {
                    nextX.X = obj.Rect.X - this.Rect.Width;
                }
                else
                {
                    nextX.X = obj.Rect.X + obj.Rect.Width;
                }
                
                if (obj is MovingPlatform movingWall)
                {
                    isBeingPushedByWall = true;
                    velocity.X = movingWall.Velocity.X;
                }
                else
                {
                    velocity.X = 0;
                }
                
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

        bool isSideOverlap = (player.Position.Y + player.Bounds.Height - 5f) > this.Rect.Y && 
                             (player.Position.Y + 5f) < (this.Rect.Y + this.Rect.Height);

        if (isSideOverlap && Raylib.CheckCollisionRecs(this.Rect, player.Bounds))
        {
            float boxCenter = this.Rect.X + this.Rect.Width / 2;
            float playerCenter = player.Position.X + player.Bounds.Width / 2;

            float targetX = (boxCenter < playerCenter) ? this.Rect.X + this.Rect.Width : this.Rect.X - player.Bounds.Width;

            Rectangle testBounds = player.Bounds;
            testBounds.X = targetX;
            testBounds.Y += 2f;
            testBounds.Height -= 4f;

            bool crushed = false;
            foreach (var wall in objects)
            {
                if (wall != this && wall.IsSolid && Raylib.CheckCollisionRecs(testBounds, wall.Rect))
                {
                    crushed = true;
                    break;
                }
            }

            if (crushed) player.TakeDamage(100);
            else
            {
                player.Position.X = targetX;
                player.SyncBounds();
            }
        }

        if (isGrounded)
        {
            velocity.X *= (1.0f - friction * dt); 
        }

        trueVelocity = new Vector2(
            (this.Rect.X - startPos.X) / dt,
            (this.Rect.Y - startPos.Y) / dt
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