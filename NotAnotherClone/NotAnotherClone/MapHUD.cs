using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;

namespace NotAnotherClone
{
    public class MapHUD : UIImageDisplayManager
    {
        private readonly UIImageDisplay[] mapImages;
        private readonly UIImageDisplay highlightImage;
        private const string MAP_IMAGE_FILENAME = "MapHUDTile";
        private const string MAP_LINK_ICON = "MapHUDLink";

        private const int X_SCALE = 37;
        private const int Y_SCALE = 25;
        private const int X_POS = 800;
        private const int Y_POS = 480;

        private Dictionary<string, LevelData> AllLevelData = LevelFactory.Instance.LevelData;


        public MapHUD(Game1 game, Vector2 displayOffset, Layer layer)
        {
            InitalizeDisplay(game, displayOffset);

            mapImages = new UIImageDisplay[AllLevelData.Count];
        

            var mapSprite = SpriteFactory.Instance.GetSingleSprite(MAP_IMAGE_FILENAME);

            var roomConnectLeft     = SpriteFactory.Instance.GetSingleSprite(MAP_IMAGE_FILENAME);
            var roomConnectRight    = SpriteFactory.Instance.GetSingleSprite(MAP_IMAGE_FILENAME);
            var roomConnectUp       = SpriteFactory.Instance.GetSingleSprite(MAP_IMAGE_FILENAME);
            var roomConnectDown     = SpriteFactory.Instance.GetSingleSprite(MAP_IMAGE_FILENAME);

            var mapHighlightSprite = SpriteFactory.Instance.GetSingleSprite(MAP_LINK_ICON);

            for (int i = 0; i < mapImages.Length; i++)
            {
                mapImages[i] = new UIImageDisplay(game, Vector2.Zero, mapSprite, layer);
            }

            // Image to highlight link
            highlightImage = new UIImageDisplay(game, Vector2.Zero, mapHighlightSprite, layer);

            //UpdateHealth();

            // TEMP FIX, TODO. This fixes an issue where the highlight square doesnt go to
            // link on loading the game
            highlightImage.MoveTo(DisplayOffset + new Vector2(0, 0));
            
            ChangePosition(MainCamera.Self.Position);
            MainCamera.Self.OnPositionChanged += ChangePosition;
        }

        //Take the level data positions, normalize to a grid, multiply back out a bit
        protected void ChangePosition(Vector2 newPosition)
        {
            float x_pos;
            float y_pos;


            //switch to regular for loop? 
            int i = 0;
            foreach (LevelData ld in AllLevelData.Values) {

                x_pos = ld.location.X / X_POS; //Magic numbers but if we end up changing how levels are laid out we can alter these lines
                y_pos = ld.location.Y / Y_POS;

                x_pos *= X_SCALE;
                y_pos *= Y_SCALE;

                mapImages[i].MoveTo(DisplayOffset + new Vector2(x_pos, y_pos));

                if (GoToNextRoom.CurrentRoomName.Equals(ld.levelName, StringComparison.Ordinal))
                {
                    highlightImage.MoveTo(DisplayOffset + new Vector2(x_pos, y_pos)); 

                }
                
                i++;
            }
        }
  
        public override void DestroySelf()
        {
            base.DestroySelf();
            MainCamera.Self.OnPositionChanged -= ChangePosition;
        }
    }
}
