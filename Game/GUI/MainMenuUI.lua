MainMenuUI = {
    { type = "label", text = "MY AWESOME ENGINE", x = 250, y = 50, size = 40 },
    
    { type = "button", text = "PLAY GAME", x = 300, y = 150, 
      OnClick = function() 
          Game.ChangeState("Playing") 
          GUI.Clear() 
      end 
    },
    
    { type = "button", text = "LEVEL EDITOR", x = 300, y = 220, 
      OnClick = function() 
          GUI.LoadScreenByName("EditorSelectUI") 
      end 
    }
}

EditorSelectUI = {
    { type = "label", text = "SELECT A LEVEL TO EDIT", x = 250, y = 50, size = 30 },

    { type = "button", text = "Edit Level 1", x = 300, y = 120, 
      OnClick = function() 
          Game.ChangeWorld("Level1")   
          Game.ChangeState("Editor")    
          GUI.LoadScreenByName("EditorUI")                   
      end 
    },

    { type = "button", text = "Create New Level", x = 300, y = 190, 
      OnClick = function() 
          GUI.LoadScreenByName("NewLevelCreatorUI")
      end 
    },

    -- The "BACK" button
    { type = "button", text = "<- BACK TO MAIN MENU", x = 300, y = 350, 
      OnClick = function() 
          GUI.LoadScreenByName("MainMenuUI") 
      end 
    }
}

EditorUI = {
    { type = "panel", x = 0, y = 0, w = 200, h = 450, c = {40, 40, 40, 240} },
    { type = "label", text = "PALETTE", x = 20, y = 10, size = 20, c = {255, 255, 0, 255} },

    { 
        type = "list", x = 10, y = 40, w = 180, h = 200,
        items = {
            "platform", "moveable_platform", "moving_platform", 
            "special_platform", "trap", "coin", "button", "winflag"
        },
        OnSelect = function(selectedItem)
            EditorAPI.SetBrush(selectedItem)
        end
    },

    { 
        type = "slider", text = "Grid Snap", 
        x = 10, y = 250, w = 180, h = 20, 
        min = 5, max = 100, value = 50,
        OnChange = function(val) EditorAPI.SetGridSize(val) end 
    },

    { 
        type = "slider", text = "Width", 
        x = 10, y = 280, w = 180, h = 20, 
        min = 10, max = 800, value = 50,
        OnChange = function(val) EditorAPI.SetBrushWidth(val) end 
    },

    { 
        type = "slider", text = "Height", 
        x = 10, y = 310, w = 180, h = 20, 
        min = 10, max = 800, value = 50,
        OnChange = function(val) EditorAPI.SetBrushHeight(val) end 
    },

    { 
        type = "button", text = "EXIT EDITOR", x = 10, y = 380, w = 180, h = 40,
        OnClick = function()
            GUI.LoadScreenByName("MainMenuUI")
            Game.ChangeState("GUI_Only")
        end
    }
}

NewLevelCreatorUI = {
    { type = "label", text = "Coming soon...", x = 300, y = 200, size = 20 },
    { type = "button", text = "Back", x = 300, y = 300, 
      OnClick = function() GUI.LoadScreenByName("EditorSelectUI") end 
    }
}