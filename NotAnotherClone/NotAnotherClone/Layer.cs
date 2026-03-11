using System.Collections.Generic;
using System.Diagnostics;

namespace NotAnotherClone
{
    public static class LayerManager
    {
        static Dictionary<Layer, List<GameObject>> gameObjects = new Dictionary<Layer, List<GameObject>>();
        static Layer[] sortingOrder = {
            Layer.Credits,
            Layer.Background, 
            Layer.Default, 
            Layer.HUDBackground,
            Layer.HUD, 
            Layer.PauseUIBackground, 
            Layer.PauseUI,
            Layer.DeathUIBackground,
            Layer.DeathUI,
            
        };

        public static void DrawGameObjects()
        {
            //Debug.WriteLine("-=====-");
            foreach(Layer layer in sortingOrder)
            {
                if (gameObjects.TryGetValue(layer, out var objects))
                {
                    foreach (GameObject gameObject in objects)
                    {
                        //Debug.WriteLine("drawing " + gameObject.GetType());
                        gameObject.DrawGameObject();
                    }
                }
            }
        }

        public static void Subscribe(GameObject self, Layer layer)
        {
            if (!gameObjects.ContainsKey(layer))
            {
                gameObjects.Add(layer, new List<GameObject>());
            }

            gameObjects[layer].Add(self);
        }

        public static void Unsubscribe(GameObject self, Layer layer)
        {
            Debug.Assert(gameObjects.ContainsKey(layer) && gameObjects[layer].Contains(self));

            gameObjects[layer].Remove(self);
        }
    }

    public enum Layer
    {
        Background,
        Default,
        HUDBackground,
        HUD,
        PauseUIBackground,
        PauseUI,
        DeathUIBackground,
        DeathUI,
        Credits,
    }


}