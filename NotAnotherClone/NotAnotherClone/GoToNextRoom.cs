using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace NotAnotherClone
{
    public class GoToNextRoom : ICommand
    {
        private readonly Game1 game;
        private readonly Vector2 direction;
        private const int ROOM_WIDTH = 790;
        private const int ROOM_HEIGHT = 480;
        private readonly Vector2 linkPositionOffset;
        private static string currentRoomName = FIRST_ROOM;
        private const string NONE = "none";
        private const string FIRST_ROOM = "entryLevel";
        public static string CurrentRoomName => currentRoomName;

        private static Dictionary<Vector2, Vector2> linkPositions = new()
        {
            {Directions.RIGHT, new Vector2(ROOM_WIDTH * 0.05f, ROOM_HEIGHT / 2) },
            {Directions.LEFT, new Vector2(ROOM_WIDTH * 0.9f, ROOM_HEIGHT / 2)},
            {Directions.UP, new Vector2(ROOM_WIDTH / 2, ROOM_HEIGHT * 0.8f)},
            {Directions.DOWN, new Vector2(ROOM_WIDTH / 2, ROOM_HEIGHT * 0.1f)}
        };

        public GoToNextRoom(Vector2 direction, Game1 game)
        {
            this.direction = direction;
            this.game = game;
            linkPositionOffset = linkPositions[direction];
            game.OnRestart += ResetCounter;
        }
        public void UseCommand()
        {
            string previousRoom = currentRoomName;
            var nextRoomPosition = GotoNextRoom();

            if (currentRoomName.Equals(previousRoom, System.StringComparison.Ordinal)) return;
            MainCamera.Self.PanCameraTo(nextRoomPosition);
            game.Player.MoveTo(nextRoomPosition + linkPositionOffset);
        }

        private Vector2 GotoNextRoom()
        {
            string nextRoom = NONE;
            LevelData currentRoom = LevelFactory.Instance.GetRoomData(currentRoomName);

            if (direction.Equals(Directions.UP))
            {
                nextRoom = currentRoom.northDoor;
            }
            else if (direction.Equals(Directions.DOWN))
            {
                nextRoom = currentRoom.southDoor;
            }
            else if (direction.Equals(Directions.LEFT))
            {
                nextRoom = currentRoom.westDoor;
            }
            else if (direction.Equals(Directions.RIGHT))
            {
                nextRoom = currentRoom.eastDoor;
            }

            currentRoomName = nextRoom != NONE ? nextRoom : currentRoomName;
            SoundEffects.Instance.PlaySound(SoundEffects.Sounds.RoomSound);
            return LevelFactory.Instance.GetRoomData(currentRoomName).location;
        }

        public void ResetCounter()
        {
            currentRoomName = FIRST_ROOM;
            game.OnRestart -= ResetCounter;
        }
    }
}
