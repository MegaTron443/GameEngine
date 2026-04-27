MainMenuUI = {
    { 
        type = "button", text = "PLAY GAME", 
        x = 300, y = 150, w = 200, h = 50, 
        OnClick = function()
            Game.ChangeState("Playing")
            GUI.Clear()
        end
    },
    { 
        type = "button", text = "EDITOR", 
        x = 300, y = 220, w = 200, h = 50, 
        OnClick = function()
            Game.ChangeState("LevelEditor")
            GUI.Clear()
        end
    },
    { 
        type = "button", text = "QUIT", 
        x = 300, y = 290, w = 200, h = 50, 
        OnClick = function()
            Game.QuitGame()
        end
    }
}