using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Xna.Framework;

/* LevelFactory class
 * created by Maguire to convert JSON files to level
 */

namespace NotAnotherClone
{
    public static class UIDisplayCreator
    {
        private static Vector2 HUD_HEART_COUNTER_DISPLAY_LOCATION = new Vector2(500, 520);
        private static Vector2 UI_HEART_COUNTER_DISPLAY_LOCATION = new Vector2(500, 520);
        private static Vector2 HUD_COLLECTABLE_DISPLAY_LOCATION = new Vector2(615, 530);
        private static Vector2 UI_COLLECTABLE_DISPLAY_LOCATION = new Vector2(615, 530);
        private static Vector2 HUD_ITEM_LAYOUT_DISPLAY_LOCATION = new Vector2(720, 535);
        private static Vector2 HUD_BACKGROUND_DISPLAY_LOCATION = new Vector2(0, 512);
        private static Vector2 UI_INVENTORY_DISPLAY_LOCATION = new Vector2(15, 80);
        private static Vector2 HUD_SCORE_DISPLAY_LOCATION = new Vector2(320, 520);
        private static Vector2 UI_SCORE_DISPLAY_LOCATION = new Vector2(320, 520);

        //temporary string values for items
        private static Vector2 CREDITS_LOCATION = new Vector2(0, 0);
        
        private static Vector2 HUD_MAP_DISPLAY_LOCATION = new Vector2(150, 600);
        private static Vector2 UI_MAP_DISPLAY_LOCATION = new Vector2(450, 200);
        private static Vector2 UI_MAP_BACKGROUND_DISPLAY_LOCATION = new Vector2(350, 100);

        private static Vector2 DEATH_MESSAGE_DISPLAY_LOCATION = new Vector2(200, 200);
        private static string DEATH_MESSAGE_STRING = "LINK HAS DIED\n \nRetry? Y / N";

        public static void CreateDisplay(Game1 game)
        {  
            _ = new HeartCounterDisplay(game, game.Player, HUD_HEART_COUNTER_DISPLAY_LOCATION, Layer.HUD);
            _ = new HeartCounterDisplay(game, game.Player, UI_HEART_COUNTER_DISPLAY_LOCATION, Layer.PauseUI);
            _ = new CollectablesDisplay(game, HUD_COLLECTABLE_DISPLAY_LOCATION, Layer.HUD);
            _ = new CollectablesDisplay(game, UI_COLLECTABLE_DISPLAY_LOCATION, Layer.PauseUI);
            _ = new ItemLayout(game, HUD_ITEM_LAYOUT_DISPLAY_LOCATION, Layer.HUD);
            _ = new MapHUD(game, HUD_MAP_DISPLAY_LOCATION, Layer.HUD);
            _ = new MapPauseBackground(game, UI_MAP_BACKGROUND_DISPLAY_LOCATION, Layer.PauseUIBackground);
            _ = new MapPause(game, UI_MAP_DISPLAY_LOCATION, Layer.PauseUI);
            _ = new InventoryDisplay(game, UI_INVENTORY_DISPLAY_LOCATION, Layer.PauseUI);
            _ = new HUDBackgroundDisplay(game, HUD_BACKGROUND_DISPLAY_LOCATION, Layer.HUDBackground);
            _ = new Credits(game, CREDITS_LOCATION, Layer.Credits);
            _ = new ScoreDisplay(game, HUD_SCORE_DISPLAY_LOCATION, Layer.HUD);
            _ = new ScoreDisplay(game, UI_SCORE_DISPLAY_LOCATION, Layer.PauseUI);
        }

        public static void CreateDeathDisplay(Game1 game)
        {
            _ = new UITextDisplay(game, DEATH_MESSAGE_DISPLAY_LOCATION, DEATH_MESSAGE_STRING, Color.White, Layer.DeathUI);
        }
    }

}

