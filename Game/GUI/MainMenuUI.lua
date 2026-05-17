function HexToRGBA(hex)
    hex = hex:gsub("#", "")
    if string.len(hex) >= 6 then
        local r = tonumber("0x" .. hex:sub(1, 2)) or 255
        local g = tonumber("0x" .. hex:sub(3, 4)) or 255
        local b = tonumber("0x" .. hex:sub(5, 6)) or 255
        local a = 255
        if string.len(hex) == 8 then
            a = tonumber("0x" .. hex:sub(7, 8)) or 255
        end
        return {r, g, b, a}
    end
    return nil
end

function px(percent) return (percent / 100.0) * Game.ScreenWidth() end
function py(percent) return (percent / 100.0) * Game.ScreenHeight() end

MainMenuUI = {
    { type = "panel", x = 0, y = 0, w = px(100), h = py(100), c = {20, 20, 25, 200} },
    
    { type = "label", text = "ENGINE", x = px(30), y = py(15), size = 40, c = {255, 255, 255, 255} },
    
    { type = "button", text = "PLAY GAME", x = px(40), y = py(40), w = px(20), h = 45, 
      OnClick = function() 
          Game.ChangeState("Playing") 
          GUI.Clear() 
      end 
    },
    
    { type = "button", text = "LEVEL EDITOR", x = px(40), y = py(55), w = px(20), h = 45, 
      OnClick = function()
          GUI.Clear() 
          GUI.OpenWindow("EditorSelectUI") 
      end 
    }
}

EditorSelectUI = {
    { type = "panel", x = 0, y = 0, w = px(100), h = py(100), c = {20, 20, 25, 220} },
    { type = "label", text = "SELECT A LEVEL TO EDIT", x = px(28), y = py(15), size = 30, c = {200, 200, 200, 255} },

    { type = "button", text = "Edit Level 1", x = px(40), y = py(35), w = px(20), h = 40, 
      OnClick = function() 
          GUI.Clear()
          Game.ChangeWorld("Level1")   
          Game.ChangeState("Editor")    
          GUI.OpenWindow("EditorUI")                  
      end 
    },

    { type = "button", text = "Create New Level", x = px(40), y = py(48), w = px(20), h = 40, 
      OnClick = function() 
            GUI.Clear()
            GUI.OpenWindow("NewLevelCreatorUI")
      end 
    },

    { type = "button", text = "<- BACK TO MAIN MENU", x = px(40), y = py(75), w = px(20), h = 40, 
      OnClick = function() 
            GUI.Clear()
            GUI.OpenWindow("MainMenuUI") 
      end 
    }
}

EditorUI = {
    { type = "panel", x = 0, y = 0, w = px(25), h = py(100), c = {35, 35, 40, 250} },
    { type = "label", text = "TOOLS", x = px(2), y = py(3), size = 20, c = {255, 215, 0, 255} },
    
    { type = "button", text = "<< HIDE", x = px(15), y = py(3), w = px(8), h = 25,
      OnClick = function()
          GUI.CloseWindow("EditorUI"); GUI.CloseWindow("ColorPickerUI"); GUI.CloseWindow("InspectorUI");
          GUI.OpenWindow("EditorHiddenUI")
          EditorAPI.SetPanelWidth(0);
      end
    },

    { type = "button", text = "<< TOOLS", x = px(25), y = py(3), w = px(8), h = 25,
      OnClick = function()
          GUI.OpenWindow("ToolbarUI")
      end
    },

    { 
        type = "list", x = px(2), y = py(10), w = px(21), h = py(30),
        items = {
            "platform", "moveable_platform", "moving_platform", 
            "special_platform", "trap", "coin", "button", "winflag"
        },
        OnSelect = function(item) EditorAPI.SetBrush(item) end
    },
    

    { type = "button", text = "Open Color Menu", x = px(2), y = py(43), w = px(21), h = 35, OnClick = function() GUI.OpenWindow("ColorPickerUI") end },

    { type = "label", text = "Snap:", x = px(2), y = py(55), size = 15, c = {255,255,255,255} },
    { type = "slider", id = "snapSlider", x = px(6), y = py(55), w = px(12), h = 20, min = 5, max = 100, value = 50, 
    OnChange = function(v) EditorAPI.SetGridSize(v); GUI.SetTextBoxText("snapInput", tostring(math.floor(v))) end },
    { type = "textbox", id = "snapInput", x = px(19), y = py(54), w = px(4), h = 22, text = "50", max = 3, 
    OnChange = function(t) 
        local v = tonumber(t)
        if v then 
            EditorAPI.SetGridSize(v) 
            GUI.SetSliderValue("snapSlider", v)
        end 
    end 
    },

    { type = "label", text = "W:", x = px(2), y = py(62), size = 15, c = {255,255,255,255} },
    { type = "slider", id = "wSlider", x = px(6), y = py(62), w = px(12), h = 20, min = 10, max = 800, value = 50, 
    OnChange = function(v) EditorAPI.SetBrushWidth(v); GUI.SetTextBoxText("wInput", tostring(math.floor(v))) end },
    { type = "textbox", id = "wInput", x = px(19), y = py(61), w = px(4), h = 22, text = "50", max = 4, 
    OnChange = function(t) 
        local v = tonumber(t)
        if v then 
            EditorAPI.SetBrushWidth(v) 
            GUI.SetSliderValue("wSlider", v)
        end 
    end 
    },

    { type = "label", text = "H:", x = px(2), y = py(69), size = 15, c = {255,255,255,255} },
    { type = "slider", id = "hSlider", x = px(6), y = py(69), w = px(12), h = 20, min = 10, max = 800, value = 50, 
    OnChange = function(v) EditorAPI.SetBrushHeight(v); GUI.SetTextBoxText("hInput", tostring(math.floor(v))) end },
    { type = "textbox", id = "hInput", x = px(19), y = py(68), w = px(4), h = 22, text = "50", max = 4, 
    OnChange = function(t) 
        local v = tonumber(t)
        if v then 
            EditorAPI.SetBrushHeight(v) 
            GUI.SetSliderValue("hSlider", v)
        end 
    end 
    },

    { type = "button", text = "EXIT EDITOR", x = px(2), y = py(88), w = px(21), h = 45, OnClick = function() GUI.Clear(); GUI.OpenWindow("MainMenuUI"); Game.ChangeState("GUI_Only") end }
}

function OpenInspector()
    local obj = EditorAPI:GetInspectedObject()
    if not obj then return end
    local tempScriptContent = obj.script

    local ui = {}
    local fields = {}
    local innerY = 10

    local function AddNumberField(key, val)
        table.insert(fields, { type = "label", text = key .. ":", x = 10, y = innerY, size = 15, c = {200, 200, 200, 255} })
        innerY = innerY + 20
        
        table.insert(fields, { type = "textbox", text = tostring(val), x = 10, y = innerY, w = 150, h = 25,
            OnChange = function(newVal)
                local num = tonumber(newVal)
                if num then EditorAPI:SetInspectedNumber(key, num) end
            end
        })
        innerY = innerY + 35
    end

    for k, v in pairs(obj) do
        if k ~= "type" and k ~= "c" and k ~= "script" and k ~= "Objects" then
            if type(v) == "number" then AddNumberField(k, v) end        end
    end

    
    -- Main Background
    table.insert(ui, { type = "panel", x = px(70), y = py(10), w = px(28), h = py(80), c = {35, 35, 40, 255} })
    
    -- Header
    table.insert(ui, { type = "header", text = "Inspect: " .. string.upper(tostring(obj.type)), x = px(70), y = py(10), w = px(28), h = 30 })
    
    -- Nested Fields Panel
    table.insert(ui, { type = "panel", scrollable = true, elements = fields, x = px(71), y = py(15), w = px(26), h = py(40), c = {30, 30, 35, 255} })

    -- Code Editor & Save Button
    if obj.script ~= nil then
        table.insert(ui, { type = "label", text = "Script:", x = px(71), y = py(56), size = 15, c = {100, 255, 100, 255} })
        
        table.insert(ui, { type = "code_editor", id = "inspScript", text = obj.script, 
            x = px(71), y = py(60), w = px(26), h = py(28),
            OnChange = function(val) tempScriptContent = val end 
        })

        table.insert(ui, { type = "button", text = "Compile & Reload", x = px(71), y = py(90), w = px(26), h = py(5), c = {50, 150, 50, 255},
            OnClick = function() 
                EditorAPI:SetInspectedString("script", tempScriptContent) 
                EditorAPI:RequestReload();
            end 
        })
    end

    -- Close Button
    table.insert(ui, { type = "button", text = "X", x = px(95), y = py(10.5), w = 20, h = 20, c = {180, 60, 60, 255}, 
          OnClick = function() EditorAPI:SetTool("none"); GUI.CloseWindow("InspectorUI") end })

    InspectorUI = ui
    GUI.OpenWindow("InspectorUI")
end

InspectorUI = {
    { type = "panel", x = px(30), y = py(10), w = px(35), h = py(70), c = {45, 45, 55, 240} },
    { type = "label", text = "OBJECT INSPECTOR", x = px(32), y = py(12), size = 20, c = {255, 255, 255, 255} },
    { type = "button", text = "X", x = px(62), y = py(12), w = 25, h = 25, OnClick = function() GUI.CloseWindow("InspectorUI") end },
    
    { type = "label", text = "Type:", x = px(32), y = py(20), size = 15, c = {200, 200, 200, 255} },
    
    { type = "label", id = "inspType", text = "type", x = px(36), y = py(20), size = 15, c = {255, 255, 0, 255} },

    { type = "label", text = "X Pos:", x = px(32), y = py(26), size = 15, c = {255, 255, 255, 255} },
    { type = "textbox", id = "inspX", x = px(37), y = py(25), w = px(10), h = 25, text = "0", max = 5,
      OnChange = function(val) local v = tonumber(val); if v then EditorAPI.SetInspectedNumber("x", v) end end },

    { type = "label", text = "Y Pos:", x = px(32), y = py(32), size = 15, c = {255, 255, 255, 255} },
    { type = "textbox", id = "inspY", x = px(37), y = py(31), w = px(10), h = 25, text = "0", max = 5,
      OnChange = function(val) local v = tonumber(val); if v then EditorAPI.SetInspectedNumber("y", v) end end },

    { type = "label", text = "Object Script / Function (Lua):", x = px(32), y = py(40), size = 15, c = {100, 255, 100, 255} },
    { type = "code_editor", id = "inspScript", x = px(32), y = py(45), w = px(31), h = py(25), text = "",
      OnChange = function(val) EditorAPI.SetInspectedString("script", val) end 
    }
}

EditorHiddenUI = {
    { 
        type = "button", text = ">>", x = 5, y = 5, w = 40, h = 40,
        OnClick = function()
            GUI.CloseWindow("EditorHiddenUI")
            GUI.OpenWindow("EditorUI")
            EditorAPI.SetPanelWidth(200);
        end
    }
}

ToolbarUI = {
    { type = "panel", x = px(48), y = py(2), w = px(50), h = py(8), c = {35, 35, 40, 255} },
    { type = "button", text = "Paint",   x = px(50), y = py(3), w = 60, h = 30, c = {100, 100, 100, 255}, OnClick = function() EditorAPI:SetTool("paint") end },
    { type = "button", text = "Erase",   x = px(58), y = py(3), w = 60, h = 30, c = {150, 80, 80, 255}, OnClick = function() EditorAPI:SetTool("erase") end }, -- NEW ERASER!
    { type = "button", text = "Move",    x = px(66), y = py(3), w = 60, h = 30, c = {100, 100, 100, 255}, OnClick = function() EditorAPI:SetTool("move") end },
    { type = "button", text = "Resize",  x = px(74), y = py(3), w = 60, h = 30, c = {100, 100, 100, 255}, OnClick = function() EditorAPI:SetTool("resize") end },
    { type = "button", text = "Inspect", x = px(82), y = py(3), w = 60, h = 30, c = {100, 100, 100, 255}, OnClick = function() EditorAPI:SetTool("inspect") end },
    { type = "button", text = "Close",   x = px(90), y = py(3), w = 60, h = 30, c = {180, 60, 60, 255},   OnClick = function() EditorAPI:SetTool("none"); GUI.CloseWindow("ToolbarUI") end },
}

ColorPickerUI = {
    { type = "panel", x = px(70), y = py(10), w = px(28), h = py(50), c = {45, 45, 55, 255} },
    { type = "label", text = "COLOR SETTINGS", x = px(72), y = py(13), size = 15, c = {200, 200, 200, 255} },
    
    { 
        type = "button", text = "X", x = px(93), y = py(12), w = 25, h = 25,
        OnClick = function() GUI.CloseWindow("ColorPickerUI") end
    },

    {
        type = "colorwheel", x = px(74), y = py(20), r = 50,
        OnSelect = function(colorTable, hexStr)
            EditorAPI.SetBrushColor(colorTable)
            
            GUI.SetTextBoxText("hexInput", hexStr) 
        end
    },

    { type = "label", text = "HEX:", x = px(72), y = py(48), size = 15, c = {255,255,255,255} },
    { 
        type = "textbox", id = "hexInput", x = px(80), y = py(46), w = px(15), h = 30, text = "#FFFFFF", max = 7,
        OnChange = function(hexText)
            local rgbaTable = HexToRGBA(hexText)
            if rgbaTable ~= nil then
                EditorAPI.SetBrushColor(rgbaTable)
            end
        end
    }
}

NewLevelCreatorUI = {
    { type = "panel", x = 0, y = 0, w = px(100), h = py(100), c = {20, 20, 25, 220} },
    { type = "label", text = "Coming soon...", x = px(40), y = py(40), size = 25, c = {255,255,255,255} },
    { type = "button", text = "<- Back", x = px(40), y = py(60), w = px(20), h = 40,
      OnClick = function() 
          GUI.Clear()
          GUI.OpenWindow("EditorSelectUI") 
      end 
    }
}

function OpenGitUI()
    local ui = {
        { type = "header", text = "GIT History Tree", x = px(20), y = py(20), w = px(60), h = 30 },
        { type = "panel", x = px(20), y = py(20) + 30, w = px(60), h = py(60), c = {30, 30, 35, 240} },
        
        { type = "button", text = "Undo", x = px(21), y = py(20) + 40, w = 80, h = 30, 
          OnClick = function() Git:Undo() end 
        },
        { type = "button", text = "Redo", x = px(21) + 90, y = py(20) + 40, w = 80, h = 30, 
          OnClick = function() Git:Redo() end 
        },
        { type = "button", text = "X", x = px(80) - 35, y = py(20) + 5, w = 30, h = 20, c = {180, 60, 60, 255}, 
          OnClick = function() GUI.CloseWindow("GitUI"); EditorAPI:SetTool("none") end 
        },

        { type = "panel", scrollable = true, x = px(21), y = py(20) + 80, w = px(58), h = py(60) - 90, c = {20, 20, 25, 255},
          elements = {
              { type = "git_tree", x = 0, y = 0, w = 2000, h = 2000 }
          }
        }
    }

    GitUI = ui
    GUI.CloseWindow("GitUI")
    GUI.OpenWindow("GitUI")
end