using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection.Emit;

namespace NotAnotherClone
{
    public class MapPause : UIImageDisplayManager
    {
        private readonly UIImageDisplay[] mapImages;
        private readonly UIImageDisplay[] mapDoorImages; // Connectors between the rooms
        private readonly UIImageDisplay highlightImage;
        private const string MAP_IMAGE_FILENAME = "MapPauseTile";
        private const string MAP_LINK_ICON = "MapPauseLink";

        private const string MAP_CONNECT_LEFT_FILENAME = "MapPauseLeft";
        private const string MAP_CONNECT_RIGHT_FILENAME = "MapPauseRight";
        private const string MAP_CONNECT_UP_FILENAME = "MapPauseUp";
        private const string MAP_CONNECT_DOWN_FILENAME = "MapPauseDown";

        private const int X_SCALE = 25;
        private const int Y_SCALE = 25;
        private const int X_POS = 800;
        private const int Y_POS = 480;

        private Dictionary<string, LevelData> AllLevelData = LevelFactory.Instance.LevelData;


        public MapPause(Game1 game, Vector2 displayOffset, Layer layer)
        {
            InitalizeDisplay(game, displayOffset);
           
            mapImages = new UIImageDisplay[AllLevelData.Count];
            mapDoorImages = new UIImageDisplay[AllLevelData.Count * 4]; //4 exits per room, MAX amount of images needed

            // Map tiles
            var mapSprite = SpriteFactory.Instance.GetSingleSprite(MAP_IMAGE_FILENAME);
            var mapHighlightSprite = SpriteFactory.Instance.GetSingleSprite(MAP_LINK_ICON);
            
            // Connectors between rooms
            var mapLeftSprite = SpriteFactory.Instance.GetSingleSprite(MAP_CONNECT_LEFT_FILENAME);
            var mapRightSprite = SpriteFactory.Instance.GetSingleSprite(MAP_CONNECT_RIGHT_FILENAME);
            var mapUpSprite = SpriteFactory.Instance.GetSingleSprite(MAP_CONNECT_UP_FILENAME);
            var mapDownSprite = SpriteFactory.Instance.GetSingleSprite(MAP_CONNECT_DOWN_FILENAME);
      
            //Add all images
            for (int i = 0; i < mapImages.Length; i++)
            {
                mapImages[i] = new UIImageDisplay(game, Vector2.Zero, mapSprite, layer);

                for (int j = 0; j < 4; j++)
                {
                    // [left image 1, right image 1, up image 1, down image 1, left image 2, right image 2 . . .]
                    mapDoorImages[i * 4 + 0] = new UIImageDisplay(game, Vector2.Zero, mapLeftSprite, layer);
                    mapDoorImages[i * 4 + 1] = new UIImageDisplay(game, Vector2.Zero, mapRightSprite, layer);
                    mapDoorImages[i * 4 + 2] = new UIImageDisplay(game, Vector2.Zero, mapUpSprite, layer);
                    mapDoorImages[i * 4 + 3] = new UIImageDisplay(game, Vector2.Zero, mapDownSprite, layer);
                }

            }

         
            // Image to highlight link
            highlightImage = new UIImageDisplay(game, Vector2.Zero, mapHighlightSprite, layer);

            //UpdateHealth();


            // TEMP FIX, TODO. This fixes an issue where the highlight square doesnt go to
            // link on loading the game
            highlightImage.MoveTo(MainCamera.Self.Position + DisplayOffset + new Vector2(0, 0));
            
            MainCamera.Self.OnPositionChanged += ChangePosition;
        }

        //Take the level data positions, normalize to a grid, multiply back out a bit
        protected void ChangePosition(Vector2 newPosition)
        {
            float x_pos;
            float y_pos;


            //switch to regular for loop? 
            int i = 0; // each room
        
            foreach (LevelData ld in AllLevelData.Values) {

                x_pos = ld.location.X / X_POS; //Magic numbers but if we end up changing how levels are laid out we can alter these lines
                y_pos = ld.location.Y / Y_POS;

                x_pos *= X_SCALE;
                y_pos *= Y_SCALE;

                // move each map image to where it is on the grid
                mapImages[i].MoveTo(DisplayOffset + new Vector2(x_pos, y_pos));
    
                // Move the link indicator to where link is
                if (GoToNextRoom.CurrentRoomName.Equals(ld.levelName, StringComparison.Ordinal))
                {
                    highlightImage.MoveTo(DisplayOffset + new Vector2(x_pos, y_pos)); 

                }

                // Check each door
                if (!ld.westDoor.Equals("none", StringComparison.Ordinal))
                {
                    mapDoorImages[i * 4 + 0].MoveTo(DisplayOffset + new Vector2(x_pos, y_pos));
                }
                if (!ld.eastDoor.Equals("none", StringComparison.Ordinal))
                {
                    mapDoorImages[i * 4 + 1].MoveTo(DisplayOffset + new Vector2(x_pos, y_pos));
                }
                if (!ld.northDoor.Equals("none", StringComparison.Ordinal))
                {
                    mapDoorImages[i * 4 + 2].MoveTo(DisplayOffset + new Vector2(x_pos, y_pos));
                }
                if (!ld.southDoor.Equals("none", StringComparison.Ordinal))
                {
                    mapDoorImages[i * 4+ 3].MoveTo(DisplayOffset + new Vector2(x_pos, y_pos));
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
