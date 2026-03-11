using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;

/* LevelFactory class
 * created by Maguire to convert JSON files to level
 */

namespace NotAnotherClone
{

    public class LevelFactory
    {
        private static readonly int SCREEN_WIDTH = 800;
        private static readonly int SCREEN_HEIGHT = 480;
        private string BRICK_BLOCK_STRING = "brickBlock";
        private string LEVEL_DATA_STRING = "LevelData";

        private readonly Dictionary<string, LevelData> loadedLevelData = new Dictionary<string, LevelData>();
        
        //Allows access to LevelData for the Map and other things possibly
        public Dictionary<string, LevelData> LevelData => loadedLevelData;


        public LevelData GetRoomData(string roomName)
        {
            Debug.Assert(roomName != null, "YOU HAVE A NULL ROOMNAME");
            Debug.Assert(loadedLevelData.ContainsKey(roomName.ToLower(CultureInfo.InvariantCulture)), "KEY: " + roomName + " is not valid");
            return loadedLevelData[roomName.ToLower(CultureInfo.InvariantCulture)];
        }

        private static readonly LevelFactory instance = new LevelFactory();

        public int TotalRoomsInGame => loadedLevelData.Count;

        public static LevelFactory Instance
        {
            get
            {
                return instance;
            }
        }

        private LevelFactory()
        {
        }

        public void LoadLevelsIntoGame(Game1 game)
        {
            int blockSize = SpriteFactory.Instance.GetSpriteSize(BRICK_BLOCK_STRING).Width;
            //var room = new MainRoom(game);

            foreach (var level in loadedLevelData.Values)
            {
                // Method to create level, position can be obtained by doing level.location and file name is level.backgroundFile
                // You can add to the GetGameObject thing in level helper's dictionary the creation method for level backgrounds
                // So that you can simply call LevelHelper.GetGameObject(level.backgroundFile, game, level.location);
                // Thanks in advance :)
                foreach (var entity in level.entities)
                {
                    GameObjectFactory.GetGameObject(entity.gameObject, game, entity.location + level.location); // This will create each object for the room
                }
                GenerateWalls(game, blockSize, level);
            }

        }

        private static void GenerateWalls(Game1 game, int blockSize, LevelData level)
        {

            //Basic Walls and Data
            string wall = "BlockBrick";
            int totalBlocksTall = (int)Math.Ceiling(SCREEN_HEIGHT / (float)blockSize);
            int totalBlocksWide = (int)Math.Ceiling(SCREEN_WIDTH / (float)blockSize);
            bool doorSlot;

            //East
            for (int i = 0; i < totalBlocksTall; i++)
            {
                string wallToPlace;
                doorSlot = i == totalBlocksTall / 2 || i == totalBlocksTall / 2 - 1;
                bool eastDoorFound = doorSlot && IsThereADoor(level.eastDoor);          //These could be separate
                bool eastLockFound = doorSlot && IsDoorLocked(level.eastLock);          

           
                int eOffset = eastDoorFound ? (blockSize / 2) : 0;

                wallToPlace = eastDoorFound ? "BasicDoorV" : wall;
                wallToPlace = eastLockFound ? "LockedDoorV" : wallToPlace;
                GameObjectFactory.GetGameObject(wallToPlace, game, level.location + new Vector2(SCREEN_WIDTH - blockSize + eOffset, blockSize * i));

                if (!wallToPlace.Equals("BlockBrick", StringComparison.Ordinal))
                {
                    i++;
                }

            }

            //West
            for (int i = 0; i < totalBlocksTall; i++)
            {
                string wallToPlace;
                doorSlot = i == totalBlocksTall / 2 || i == totalBlocksTall / 2 - 1;
                bool westDoorFound = doorSlot && IsThereADoor(level.westDoor);
                bool westLockFound = doorSlot && IsDoorLocked(level.westLock);

                //offset so collision for lock takes priority

                int wOffset = westDoorFound ? (-blockSize / 2) : 0;

                wallToPlace = westDoorFound ? "BasicDoorV" : wall;
                wallToPlace = westLockFound ? "LockedDoorV" : wallToPlace;
                GameObjectFactory.GetGameObject(wallToPlace, game, level.location + new Vector2(wOffset, blockSize * i));

                if (!wallToPlace.Equals("BlockBrick", StringComparison.Ordinal))
                {
                    i++;
                }

            }

            //North   
            for (int i = 0; i < totalBlocksWide; i++)
            {
                string wallToPlace;

                doorSlot = i == totalBlocksWide / 2 || i == totalBlocksWide / 2 - 1;
                bool northDoorFound = doorSlot && IsThereADoor(level.northDoor);
                bool northLockFound = doorSlot && IsDoorLocked(level.northLock);
              
                int nOffset = northDoorFound ? -blockSize / 4 : 0;

                wallToPlace = northDoorFound ? "BasicDoorH" : wall;                 
                wallToPlace = northLockFound ? "LockedDoorH" : wallToPlace;
                GameObjectFactory.GetGameObject(wallToPlace, game, level.location + new Vector2(blockSize * i, nOffset));

                if (!wallToPlace.Equals("BlockBrick", StringComparison.Ordinal))
                {
                    i++;
                }
            }

            //South
            for (int i = 0; i < totalBlocksWide; i++)
            {
                string wallToPlace;

                doorSlot = i == totalBlocksWide / 2 || i == totalBlocksWide / 2 - 1;
            
                bool southDoorFound = doorSlot && IsThereADoor(level.southDoor);      
                bool southLockFound = doorSlot && IsDoorLocked(level.southLock);

                //offset so collision for lock takes priority
  
                int sOffset = southDoorFound ? blockSize / 8 : 0;

                wallToPlace = southDoorFound ? "BasicDoorH" : wall;
                wallToPlace = southLockFound ? "LockedDoorH" : wallToPlace;
                GameObjectFactory.GetGameObject(wallToPlace, game, level.location + new Vector2(blockSize * i, SCREEN_HEIGHT - blockSize / 2 + sOffset));
                
                if (!wallToPlace.Equals("BlockBrick", StringComparison.Ordinal))
                {
                    i++;
                }
            }

        }

        private static bool IsThereADoor(string nextRoomName)
        {
            return !nextRoomName.Equals("none", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsDoorLocked(string doorLock)
        {
            return doorLock.ToLowerInvariant().Equals("true", StringComparison.Ordinal);
        }

        public void LoadLevelsFromFile(ContentManager content)
        {
            LoadFiles(content);
        }

        private void LoadFiles(ContentManager content)
        {
            string filePath = Path.Combine(content.RootDirectory, LEVEL_DATA_STRING);
            var filesToLoad = Directory.GetFiles(filePath);

            foreach (var file in filesToLoad)
            {
                string fileName = file.Replace(content.RootDirectory, "");
                var loadedFile = JSONConverter.ConvertJsonToType<LevelData>(content, fileName);
                if (loadedFile.entities == null) continue;
                string label = loadedFile.levelName.ToLower(CultureInfo.InvariantCulture);

                loadedLevelData.Add(label, loadedFile);
            }
        }
    }
}

