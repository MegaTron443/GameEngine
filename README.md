# GameEngine [WIP]

A custom 2D platformer game engine built in **C#** with **Lua** scripting integration, featuring an in-engine level editor, a custom GUI framework, and built-in Git version control tools.

---

## Features

### Core Gameplay & Physics
* **Player Mechanics:** Full player controller (`Player.cs`) with responsive controls via `InputBuffer.cs` and dedicated HUD/UI bindings (`Player_Gui.cs`).
* **Platforms & Interactive Objects:**
  * Standard, moving, moveable, and special platforms (`Platform.cs`, `MovingPlatform.cs`, `MoveablePlatform.cs`, `SpecialPlatform.cs`).
  * Interactive world elements including buttons, collectible coins, traps, and win flags (`Button.cs`, `Coin.cs`, `Trap.cs`, `WinFlag.cs`).
* **Enemies & Combat:** Enemy AI entities (`Enemy.cs`) and projectile systems (`Projectile.cs`).
* **State & Level Management:** Dedicated game state tracking (`GameStates.cs`) and level progression (`LevelManager.cs`).

### In-Engine Level Editor & Git Integration
* **Visual Level Editor:** Built-in level creation and world map rendering (`LevelEditor.cs`, `WorldRenderMap.cs`).
* **Built-in Version Control:** Integrated Git operations (`GIT.cs`, `GitActions.cs`) complete with a visual Git commit/branch tree widget (`UIGitTree.cs`).

### Custom GUI Framework
A modular, from-scratch UI system (`GUIHandler.cs`) supporting custom components (`IGUIElement.cs`):
* **Standard Controls:** Buttons, checkboxes, sliders, labels, panels, lists, images, and text boxes (`UIButton`, `UICheckbox`, `UISlider`, `UILabel`, `UIPanel`, `UIList`, `UIImage`, `UITextBox`).
* **Advanced Widgets:** Integrated code editor (`UICodeEditor.cs`), color wheel picker (`UIColorWheel.cs`), draggable window headers (`UIDragHeader.cs`), and a Git tree visualizer (`UIGitTree.cs`).

### Lua Scripting & Modding
* **Script Execution:** Managed Lua runtime (`ScriptManager.cs`, `ScriptRunner.cs`, `GameAPI.cs`) initialized via `InitScript.lua`.
* **Data-Driven Configuration:** Levels, settings, and main menu layouts are defined directly in Lua (`Levels.lua`, `Settings.lua`, `MainMenuUI.lua`).

---

## Project Structure

```text
GameEngine/
├── Program.cs                  # Application entry point
├── vscode.csproj               # C# project configuration
└── Game/
    ├── Engine.cs               # Main game loop and engine core
    ├── GameAPI.cs              # Exposed API bindings for Lua scripts
    ├── GameStates.cs           # Game state definitions
    ├── InputBuffer.cs          # Input buffering system
    ├── LevelManager.cs         # Level loading and transitions
    ├── ScriptManager.cs        # Lua environment and script management
    ├── ScriptRunner.cs         # Script execution handler
    ├── InitScript.lua          # Startup Lua script
    ├── Editor/                 # Level editor, world map, and Git integration
    ├── Enemy/                  # Enemy logic and projectiles
    ├── GUI/                    # GUI handler, Lua UI scripts, and custom UIElements
    ├── GameObjects/            # Base interfaces, platforms, traps, and collectibles
    ├── LuaData/                # Lua-based level and settings definitions
    └── Player/                 # Player controller and player GUI
```
## Getting Started
### Prerequisites
- .NET SDK (compatible with the target framework in vscode.csproj)
- Raylib, MoonSharp libs.
### Running the Project
```Clone the repository:
git clone [https://github.com/megatron443/gameengine.git](https://github.com/megatron443/gameengine.git)
cd gameengine
```
### Build and run:
```dotnet run --project vscode.csproj ```
### Customization
- Editing Settings & Levels: Modify Game/LuaData/Settings.lua and Game/LuaData/Levels.lua to adjust game parameters or design custom stages outside the visual editor.
- Customizing Menus: Update Game/GUI/MainMenuUI.lua to change the layout and behavior of the main menu.
