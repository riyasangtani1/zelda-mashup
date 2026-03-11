using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;

namespace NotAnotherClone
{
    public class MapPauseBackground : UIImageDisplayManager
    {

        private readonly UIImageDisplay mapImage;
        private const string MAP_BACKGROUND_FILENAME = "MapPauseBackground";

        public MapPauseBackground(Game1 game, Vector2 displayOffset, Layer layer)
        {
            InitalizeDisplay(game, displayOffset);

            var mapSprite = SpriteFactory.Instance.GetSingleSprite(MAP_BACKGROUND_FILENAME);

            mapImage = new UIImageDisplay(game, Vector2.Zero, mapSprite, layer);

            mapImage.MoveTo(MainCamera.Self.Position + DisplayOffset + new Vector2(0, 0));

        }

        public override void DestroySelf()
        {
            base.DestroySelf();
         }
    }
}


