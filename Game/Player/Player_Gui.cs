using Raylib_cs;

public class Player_Gui
{
    private int displayHp;
    private int displayMaxHp;
    private int displayCoins;

    public void UpdateHealth(int hp, int maxHp)
    {
        displayHp = hp;
        displayMaxHp = maxHp;
    }

    public void UpdateCoins(int amount)
    {
        displayCoins = amount;
    }
    public void Draw()
    {
        DrawHealth();
        DrawCoinsUI();
    }
    private void DrawHealth()
    {
        int heartSize = 20;
        int spacing = 25;
        int startX = 20;
        int startY = 20;

        int totalHeartContainers = (displayMaxHp + 1) / 2; 

        for (int i = 0; i < totalHeartContainers; i++)
        {
            Raylib.DrawRectangle(startX + (i * spacing), startY, heartSize, heartSize, Color.DarkGray);
            Raylib.DrawRectangleLines(startX + (i * spacing), startY, heartSize, heartSize, Color.Black);
        }

        for (int i = 0; i < displayHp; i++)
        {
            int heartIndex = i / 2;
            int xPos = startX + (heartIndex * spacing);

            if (i % 2 == 0) 
            {
                Raylib.DrawRectangle(xPos, startY, heartSize / 2, heartSize, Color.Red);
            }
            else 
            {
                Raylib.DrawRectangle(xPos + (heartSize / 2), startY, heartSize / 2, heartSize, Color.Red);
            }
        }
    }
    private void DrawCoinsUI()
    {
        int screenWidth = Raylib.GetScreenWidth();
        int fontSize = 20;
        int padding = 20;

        string coinText = $"COINS: {displayCoins:D6}";
        
        int textWidth = Raylib.MeasureText(coinText, fontSize);
        int xPos = screenWidth - textWidth - padding;
        int yPos = padding;

        Raylib.DrawText(coinText, xPos + 2, yPos + 2, fontSize, Color.Black);
        Raylib.DrawText(coinText, xPos, yPos, fontSize, Color.Gold);
    }
}