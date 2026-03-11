using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace NotAnotherClone
{
    public static class GameObjectFactory
    {
        private static readonly Dictionary<string, Func<Game1, Vector2, GameObject>> ConversionTable = new()
        {
            {"EnemyBowser", (Game1 game, Vector2 position) => new EnemyBowser(game, position) },
            {"Link", (Game1 game, Vector2 position) => new Link(game, position) },
            {"EnemyGoomba", (Game1 game, Vector2 position) => new EnemyGoomba(game, position) },
            {"ItemHeart", (Game1 game, Vector2 position) => new ItemHeart(game, position) },
            {"ItemFire", (Game1 game, Vector2 position) => new ItemFire(game, position) },
            {"InventoryFire", (Game1 game, Vector2 position) => new ItemFire(game, position) },
            {"EnemyPlant", (Game1 game, Vector2 position) => new EnemyPlant(game, position) },
            {"ItemBoomerang", (Game1 game, Vector2 position) => new ItemBoomerang(game, position) },
            {"InventoryBoomerang", (Game1 game, Vector2 position) => new ItemBoomerang(game, position) },
            {"ItemStar", (Game1 game, Vector2 position) => new ItemStar(game, position) },
            {"InventoryStar", (Game1 game, Vector2 position) => new ItemStar(game, position) },
            {"ItemMagicWand", (Game1 game, Vector2 position) => new ItemMagicWand(game, position) },
            {"FirePickup", (Game1 game, Vector2 position) => new ItemPickup(game, position, "itemFire", "inventoryFire") },
            {"BoomerangPickup", (Game1 game, Vector2 position) => new ItemPickup(game, position, "itemBoomerang", "inventoryBoomerang") },
            {"WandPickup", (Game1 game, Vector2 position) => new ItemPickup(game, position, "itemMagicWand", "itemMagicWand") },
            {"StarPickup", (Game1 game, Vector2 position) => new ItemPickup(game, position, "itemStar", "itemStar") },
            {"ItemKey", (Game1 game, Vector2 position) => new ItemKey(game, position) },            
            {"ItemRupee", (Game1 game, Vector2 position) => new ItemRupee(game, position) },
            {"BasicDoorV", (Game1 game, Vector2 position) => new BasicDoor(game, position, true)},
            {"LockedDoorV", (Game1 game, Vector2 position) => new LockedDoor(game, position, true)},
            {"BasicDoorH", (Game1 game, Vector2 position) => new BasicDoor(game, position, false)},
            {"LockedDoorH", (Game1 game, Vector2 position) => new LockedDoor(game, position, false)},

            {"BlockBlank", (Game1 game, Vector2 position) => new Block(game, position, Block.BlockOptions.Blank) },
            {"BlockMystery", (Game1 game, Vector2 position) => new Block(game, position, Block.BlockOptions.Mystery) },
            {"BlockStone", (Game1 game, Vector2 position) => new Block(game, position, Block.BlockOptions.Stone) },
            {"BlockCloud", (Game1 game, Vector2 position) => new Block(game, position, Block.BlockOptions.Cloud) },
            {"BlockBrick", (Game1 game, Vector2 position) => new Block (game, position, Block.BlockOptions.Brick) },
            {"BlockTransparent", (Game1 game, Vector2 position) => new Block (game, position, Block.BlockOptions.Transparent) },
            {"EnemyPeach", (Game1 game, Vector2 position) => new EnemyPeach(game, position)},
            {"EnemyWitch", (Game1 game, Vector2 position) => new EnemyWitch(game, position)},
            {"EnemyWario", (Game1 game, Vector2 position) => new EnemyWario(game, position)},
            {"EnemySquid", (Game1 game, Vector2 position) => new EnemySquid(game, position)},
            {"EnemyGoombaBlue", (Game1 game, Vector2 position) => new EnemyGoombaBlue(game, position) },
            {"ItemTriforce", (Game1 game, Vector2 position) => new ItemTriforce(game, position) },
            {"EnemyCloudMonster", (Game1 game, Vector2 position) => new EnemyCloudMonster(game, position) }
        };

        public static GameObject GetGameObject(string gameObjectName, Game1 game, Vector2 position)
        {
            return ConversionTable[gameObjectName].Invoke(game, position);
        }
    }

}

