using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Timers;
using static System.Net.Mime.MediaTypeNames;

namespace NotAnotherClone
{
    public class Credits : UIImageDisplayManager
    {
        //All times are in milliseconds
        private static readonly int WAIT_BEFORE_ROLL = 5000;
        private static readonly int CREDIT_SPEED = 10;      //smaller equals faster

        private readonly UIImageDisplay creditImage;
        private const string CREDITS_FILENAME = "Credits";  //Credit file, same dimensions as window
        private static System.Timers.Timer aTimer = new System.Timers.Timer(WAIT_BEFORE_ROLL);
        private static System.Timers.Timer bTimer = new System.Timers.Timer(CREDIT_SPEED);

        private static int verticalOffset;

        public static void RollCredits() => aTimer.Start();

        public static void ResetCredits()
        {
            aTimer.Stop();
            bTimer.Stop();
            verticalOffset = 0;
            aTimer = new System.Timers.Timer(WAIT_BEFORE_ROLL);
            bTimer = new System.Timers.Timer(CREDIT_SPEED);
        }

        public Credits(Game1 game, Vector2 displayOffset, Layer layer)
        {

            var creditSprite = SpriteFactory.Instance.GetSingleSprite(CREDITS_FILENAME);
            creditImage = new UIImageDisplay(game, Vector2.Zero, creditSprite, layer);
            creditImage.MoveTo(MainCamera.Self.Position + displayOffset + new Vector2(0, 0));

            /*
             * Timer tutorial
             * https://learn.microsoft.com/en-us/dotnet/api/system.timers.timer?view=netframework-4.8
             */

            aTimer.Elapsed += OnTimedEventRollCredits; //How long to wait before credits
            

            bTimer.Elapsed += moveCreditsStep;          //Speed of credits (inverse)
        


        }

        private void OnTimedEventRollCredits(Object source, ElapsedEventArgs e)
        {
            bTimer.Start();
           
        }
        
        private void moveCreditsStep(Object source, ElapsedEventArgs e)
        {
            creditImage.MoveTo(MainCamera.Self.Position + new Vector2(0, -verticalOffset));
            verticalOffset++;
            if (verticalOffset >= 644)
            {
                bTimer.Stop();
            }
        }

        public override void DestroySelf()
        {
            base.DestroySelf();
         }
    }
}


