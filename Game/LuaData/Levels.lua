local Transparent = {0, 0, 0, 0}
local Red = {255, 0, 0, 255}
local Green = {0, 255, 0, 255}

WorldMap = {
    ["999,999"] = {
        Name = "Limbo",
        Objects = {
            { type = "platform", x = 0, y = 0, w = 800, h = 0, c=Transparent },
            { type = "platform", x = 0, y = 0, w = 0, h = 450, c=Transparent },
            { type = "platform", x = 0, y = 450, w = 800, h = 0, c=Transparent },
            { type = "platform", x = 800, y = 0, w = 0, h = 450, c=Transparent },
            
            { 
                type = "button", mode = "plate", x = 100, y = 430, w = 50, h = 20, c=Red, tc=Green, 
                script = [[
                    Game.TeleportPlayer(400, 225)
                    Game.ChangeLevel(0, 0)
                ]]
            },
        }
    },
    ["-1,0"] = {
        Name = "The Spike Pit",
        Objects = {
            { type = "platform", x = 0, y = 400, w = 800, h = 50, c = {100, 100, 100, 255} },
            { type = "platform", x = 300, y = 300, w = 200, h = 20, c = {150, 150, 150, 255}, isOneWay = true  },
            { type = "trap", x = 350, y = 280, w = 100, h = 20, c = {255, 0, 0, 255}, damage = 2},
            { type = "coin", x = 200, y = 200, w = 40, h = 40, amount = 10},
        }
    },
    ["0,0"] = {
        Name = "Starting Area",
        Objects = { 
            { type = "platform", x=-100, y=400, w=900, h=50, c={100, 100, 100, 255}},
            { type = "moveable_platform", x=50, y=100, w=50, h=100, c={100, 100, 100, 255}},
            
            { 
                type = "moving_platform", x=50, y=300, w=50, h=100, c=Red, vx = 20, vy = 0, isSolid = true,
                script = [[
                    if this_obj.x > 600 then
                        this_obj.vx = -100
                    elseif this_obj.x < 200 then
                        this_obj.vx = 100
                    end
                ]]
            },
        }
    },
    ["1,0"] = {
        Name = "The Forest",
        Objects = {
            { type = "platform", x=0, y=400, w=800, h=50, c={34, 139, 34, 255}},
            { type = "moveable_platform", x=100, y=100, w=50, h=100, c={100, 100, 100, 255}},
            { type = "moveable_platform", x=200, y=100, w=50, h=100, c={100, 100, 100, 255}},
            
            { 
                type = "special_platform", x=100, y = 380, w = 400, h = 20, c = Red, friction = 0.2, 
                script = [[
                    print("Stuck in mud!")
                    player:ChangeJump(-300)
                ]]
            }
        }
    },
}

print("Lua Levels loaded successfully!")