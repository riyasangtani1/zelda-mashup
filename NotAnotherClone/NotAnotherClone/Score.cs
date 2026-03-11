using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;

namespace NotAnotherClone;
public class ScoreDisplay: UIImageDisplayManager, IScore
{
    //Max Score is currently 7000
    private int score;
    private const string SCORE_TEXT = "-SCORE-";
    private const int SCORE_IMAGE_OFFSET_Y = 30;
    private const int SCORE_IMAGE_OFFSET_X = 30;
    private const int SCORE_TEXT_OFFSET_X = 14;
    UITextDisplay currentScore;
    public ScoreDisplay(Game1 game, Vector2 displayOffset, Layer layer)
	{
        InitalizeDisplay(game, displayOffset);

        score = 0;
        InventoryTracker.OnItemUpdated += ItemCollected;

        _ = new UITextDisplay(game, displayOffset + new Vector2(SCORE_TEXT_OFFSET_X, 0), SCORE_TEXT, Color.LightGray, layer);
        currentScore = new UITextDisplay(game, displayOffset + new Vector2(SCORE_IMAGE_OFFSET_X, SCORE_IMAGE_OFFSET_Y), score.ToString(CultureInfo.InvariantCulture), Color.LightGray, layer);
    }
    private Dictionary<string, int> itemsToPointsConversionTable = new Dictionary<string, int>()
    {
        {"rupee", 500 },
        {"inventoryBoomerang", 200 },
        {"inventoryFire", 300 },
        {"inventoryStar", 1000 },
        {"inventoryWand", 300 }
    };

    private void ItemCollected(string item, int amount)
    {
        if(amount > 0 && itemsToPointsConversionTable.TryGetValue(item, out int pointsGained))
        {
            ChangeScore(pointsGained);
        }
    }

    public void ChangeScore(int deltaScore)
    {
        score += deltaScore;
        Debug.WriteLine("Score: " + score);
        currentScore.UpdateText(score.ToString(CultureInfo.InvariantCulture));
    }
}
