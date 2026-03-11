using Microsoft.Xna.Framework;
using System;

namespace NotAnotherClone
{
    [Serializable]
    public struct LevelData
    {
        // Structs should have public fields so would be overly complicated to make each be a set / get method
#pragma warning disable CA1051 // Do not declare visible instance fields
        public string backgroundFile;
        public string levelName;
        public string northDoor;
        public string southDoor;
        public string westDoor;
        public string eastDoor;

        public string northLock;
        public string southLock;
        public string westLock; 
        public string eastLock;

        public Vector2 location;
        public entity[] entities;

#pragma warning restore CA1051 // Do not declare visible instance fields
    }

    [Serializable]
    public struct entity
    {
        // Structs should have public fields so would be overly complicated to make each be a set / get method
#pragma warning disable CA1051 // Do not declare visible instance fields
        public string gameObject;
        public Vector2 location;
#pragma warning restore CA1051 // Do not declare visible instance fields
    }

}

