using Raylib_cs;
using MoonSharp.Interpreter;
using System.Numerics;

public class Player
{
    private IGameObject? currentPlatform = null;
    public Vector2 Position;
    public Vector2 Velocity;
    public Rectangle Bounds;
    public Color color;
    private IGameObject? _lastPlatform;
    public Rectangle PreviousRect;
    private float speed;
    private float gravity;
    private float jumpForce;
    private bool isGrounded = false;
    private float invincibilityTimer = 0f;
    private float invincibilityDuration = 1.0f;
    private bool isInvincible => invincibilityTimer > 0;
    private float coyoteTimer = 0f;
    private float coyoteDuration = 0.15f;
    private float jumpBufferTimer = 0f;
    private float jumpBufferDuration = 0.1f;
    private float levelSwapCooldown = 0f;
    private int Health = 6;
    private int MaxHealth = 6;
    public int Coins { get; private set; } = 0;
    public bool IsGrounded => isGrounded;

    public delegate void CoinUpdateHandler(int totalCoins);
    public event CoinUpdateHandler? OnCoinTotalChange;

    public delegate void HealthHandler(int Health, int MaxHealth);
    public event HealthHandler? OnHealthChange;

    public delegate void LevelHandler(int xOffSet, int yOffSet);
    public event LevelHandler? OnLevelShift;

    public delegate void DeathHandler();
    public event DeathHandler? OnDeath;
    public event Action<Player, IGameObject>? OnPlatformChanged;
    
    public Player(Table lua)
    {       
        speed = (float)lua.Get("Speed").Number;
        gravity = (float)lua.Get("Gravity").Number;
        jumpForce = (float)lua.Get("JumpForce").Number;
        Table colTable = lua.Get("Color").Table;

        color = GetLuaColor(colTable);

        Position = new Vector2(100, 100);
        Bounds = new Rectangle(Position.X, Position.Y, 32, 32);
        OnHealthChange?.Invoke(Health, MaxHealth);
        
    }

    public void Update(float dt, List<IGameObject> platforms)
    {
        if (Health == 0)
        {
            OnDeath?.Invoke();
            Heal(MaxHealth);
        }

        if (invincibilityTimer > 0)
        {
            invincibilityTimer -= dt;
        }
        else
        {
            invincibilityTimer = 0;
        }

        if (levelSwapCooldown > 0) levelSwapCooldown -= dt;
        if (levelSwapCooldown <= 0) 
        {
            LevelHandle();
        }
    
        MoveHandle(dt, platforms);
    }
    public void LevelHandle()
    {
        int screenW = Raylib.GetScreenWidth();
        int screenH = Raylib.GetScreenHeight();
        float margin = 10f;

        var shift = (Position.X, Position.Y) switch
        {
            { X: var x, Y: _ } when x > screenW => (1, 0, margin, 0f),
            { X: var x, Y: _ } when x < 0 => (-1, 0, screenW - margin - Bounds.Width, 0f),
            { X: _, Y: var y } when y > screenH => (0, -1, 0f, margin),
            { X: _, Y: var y } when y < 0 => (0, 1, 0f, screenH - margin - Bounds.Height),
            _ => (0, 0, 0f, 0f)
        };

        if (shift != (0, 0, 0f, 0f))
        {
            if (shift.Item3 != 0) 
            {
                Position.X = shift.Item3;
                Position.Y -= 1; //Holy bugfix
            }   

            if (shift.Item4 != 0) 
            {
                Position.Y = shift.Item4;
            }

            Bounds.X = Position.X;  
            Bounds.Y = Position.Y;
            Velocity.Y = 0; 
            isGrounded = false;
            OnLevelShift?.Invoke(shift.Item1, shift.Item2);
        }
    }
    public void MoveHandle(float dt, List<IGameObject> objects)
    {
        UpdateTimers(dt);

        HandleExternalForces(dt, objects);

        HandleHorizontalMovement(dt, objects);

        HandleVerticalMovement(dt, objects);
    }

    private void UpdateTimers(float dt)
    {
        if (InputBuffer.IsKeyPressed(KeyboardKey.Space)) 
        {
            jumpBufferTimer = jumpBufferDuration;
        }

        if (jumpBufferTimer > 0) jumpBufferTimer -= dt;

        if (isGrounded) coyoteTimer = coyoteDuration;
        else coyoteTimer -= dt;
    }

    private void HandleExternalForces(float dt, List<IGameObject> objects)
    {
        if (isGrounded && currentPlatform is IMovingObject moving)
        {
            Position += moving.Velocity * dt;
            SyncBounds();
        }

        foreach (var obj in objects)
        {
            if (obj.IsSolid && obj is MovingPlatform movingWall) 
            {
                if (Math.Abs(movingWall.Velocity.X) < 0.1f) continue;

                bool isSideOverlap = (Position.Y + Bounds.Height - 5f) > obj.Rect.Y && 
                                     (Position.Y + 5f) < (obj.Rect.Y + obj.Rect.Height);

                if (isSideOverlap && Raylib.CheckCollisionRecs(Bounds, obj.Rect))
                {
                    float targetX = (movingWall.Velocity.X > 0) ? obj.Rect.X + obj.Rect.Width : obj.Rect.X - Bounds.Width;
                    
                    Rectangle testBounds = Bounds;
                    testBounds.X = targetX;
                    testBounds.Y += 2f; 
                    testBounds.Height -= 4f;

                    bool crushed = false;
                    foreach (var wall in objects)
                    {
                        if (wall != obj && wall.IsSolid && Raylib.CheckCollisionRecs(testBounds, wall.Rect))
                        {
                            crushed = true;
                            break;
                        }
                    }

                    if (crushed) TakeDamage(MaxHealth);
                    else 
                    {
                        Position.X = targetX;
                        SyncBounds();
                    }
                }
            }
        }
    }

    private void HandleHorizontalMovement(float dt, List<IGameObject> objects)
    {
        float moveInput = (Raylib.IsKeyDown(KeyboardKey.D) ? 1 : 0) - (Raylib.IsKeyDown(KeyboardKey.A) ? 1 : 0);
        
        float appliedFriction = 1.0f;
        if (currentPlatform is SpecialPlatform sp) {
            appliedFriction = sp.Friction;
        }
        
        Velocity.X = moveInput * speed * appliedFriction;

        Vector2 displacement = Velocity * dt;
        if (displacement.X == 0) return;

        Rectangle predictionX = Bounds;
        predictionX.X += displacement.X;

        bool hitWall = false;
        foreach (var obj in objects)
        {
            if (Raylib.CheckCollisionRecs(predictionX, obj.Rect))
            {
                obj.OnCollide(this);

                if (obj.IsSolid)
                {
                    if (displacement.X > 0) Position.X = obj.Rect.X - Bounds.Width;
                    else Position.X = obj.Rect.X + obj.Rect.Width;
                
                    Velocity.X = (obj is IMovingObject m) ? m.Velocity.X : 0;
                    hitWall = true;
                    break;
                }
            }
        }

        if (!hitWall) Position.X += displacement.X;
        SyncBounds();
    }

    private void HandleVerticalMovement(float dt, List<IGameObject> objects)    
    {
        if (jumpBufferTimer > 0 && coyoteTimer > 0)
        {
            Velocity.Y = jumpForce;
            isGrounded = false;
            coyoteTimer = 0;
            jumpBufferTimer = 0;
            currentPlatform = null;
        }

        Velocity.Y += gravity * dt;

        int steps = 4;
        float stepY = (Velocity.Y * dt) / steps;
        bool wasGroundedThisFrame = false;
        currentPlatform = null;

        for (int i = 0; i < steps; i++)
        {
            Position.Y += stepY;
            SyncBounds();

            foreach (var obj in objects)
            {
                if (Raylib.CheckCollisionRecs(Bounds, obj.Rect))
                {
                    obj.OnCollide(this);

                    bool shouldCollide = false;
                    if (obj.IsSolid) shouldCollide = true;
                    else if (obj is IOneWayPassable { IsOneWay: true } && Velocity.Y > 0 && !Raylib.IsKeyDown(KeyboardKey.S))
                    {
                        float previousFeetY = (Position.Y - stepY) + Bounds.Height;
                        if (previousFeetY <= obj.Rect.Y) shouldCollide = true;
                    }

                    if (shouldCollide)
                    {
                        if (Velocity.Y > 0) // Landing
                        {
                            Position.Y = obj.Rect.Y - Bounds.Height;
                            Velocity.Y = 0;
                            wasGroundedThisFrame = true;
                            currentPlatform = obj;

                            if (obj is Platform) 
                            {
                                RestorePlayerDefaults();
                            }

                            if (currentPlatform != _lastPlatform)
                            {
                                OnPlatformChanged?.Invoke(this, currentPlatform);
                                _lastPlatform = currentPlatform;
                            }
                        }
                        else if (Velocity.Y < 0 && obj.IsSolid) // Bonking Head
                        {
                            Position.Y -= stepY;
                            Velocity.Y = 0;
                        }

                        SyncBounds();
                        i = steps;
                        break;
                    }
                }
            }
        }
        isGrounded = wasGroundedThisFrame;
    }   

    public void SyncBounds()
    {   
        Bounds.X = Position.X;
        Bounds.Y = Position.Y;
    }
    public void TakeDamage(int amount)
    {
        if (invincibilityTimer > 0) return;
        ArgumentOutOfRangeException.ThrowIfLessThan(amount, 0);
        if (Health - amount <= 0)
        {
            Health = 0;
        }
        else 
        {
            Health -= amount;
        }
        invincibilityTimer = invincibilityDuration;
        OnHealthChange?.Invoke(Health, MaxHealth);
    }

    public void Heal(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(amount, 0);
        if (Health + amount > MaxHealth)
        {
            Health = MaxHealth;
        }
        else
        {
            Health += amount;
        }

        OnHealthChange?.Invoke(Health, MaxHealth);
    }

    public void QueueJump()
    {
        jumpBufferTimer = jumpBufferDuration;
    }

    public void ChangeJump(float value)
    {
        jumpForce = value;
    }

    public void ChangeSpeed(float value)
    {
        speed = value;
    }

    public void ChangeMax(int amount)
    {
        if (MaxHealth + amount < 0)
        {
            MaxHealth = 1;
        } 
        else
        {
            MaxHealth += amount;
        }

        OnHealthChange?.Invoke(Health, MaxHealth);
    }

    public void Teleport(int x, int y)
    {
        Position = new Vector2(x, y);
        Bounds.X = x;
        Bounds.Y = y;
    }

    public void AddCoins(int amount)
    {
        Coins += amount;
        OnCoinTotalChange?.Invoke(Coins);
    }
    
    private void RestorePlayerDefaults()
    {
        Table defaultPlayerSettings = ScriptManager.GetTable("Player_Config");
        if (defaultPlayerSettings != null)
        {
            ChangeJump((int)defaultPlayerSettings.Get("JumpForce").Number);
            ChangeSpeed((float)defaultPlayerSettings.Get("Speed").Number);
        }
    }

    public void Draw() 
    {   
        if (isInvincible && (int)(invincibilityTimer * 10) % 2 == 0)
        {
            Color faintColor = color;
            faintColor.A = 100; 
            Raylib.DrawRectangleRec(Bounds, faintColor);
        }
        else
        {
            Raylib.DrawRectangleRec(Bounds, color);
        }
    }


    public static Color GetLuaColor(Table t) 
    {
        return new Color((byte)t.Get("r").Number, (byte)t.Get("g").Number, (byte)t.Get("b").Number, (byte)t.Get("a").Number);
    }
}