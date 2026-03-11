using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Media;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection.Metadata;

namespace NotAnotherClone
{
    public class SpriteFactory
    {
        private const int TOTAL_DIRECTIONS = 4;
        private SpriteBatch spriteBatch;
        private ContentManager content;

        private readonly Dictionary<string, SpriteData> loadedSpriteData = new Dictionary<string, SpriteData>();
        private readonly Dictionary<string, DirectionalSprites> loadedDirectionalSpriteData = new Dictionary<string, DirectionalSprites>();
        private readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();
        

        private static readonly SpriteFactory instance = new SpriteFactory();

        public static SpriteFactory Instance
        {
            get
            {
                return instance;
            }
        }

        private SpriteFactory()
        {
        }

        public void LoadAllTextures(ContentManager content)
        {
            LoadFiles(content);
            
        }

        private void LoadFiles(ContentManager content)
        {
            string filePath = Path.Combine(content.RootDirectory, "ImageData");
            var filesToLoad = Directory.GetFiles(filePath);

            foreach (var file in filesToLoad)
            {
                string fileName = file.Replace(content.RootDirectory, "");
                string label = Path.GetFileNameWithoutExtension(file);
                var loadedFile = JSONConverter.ConvertJsonToType<SpriteData>(content, fileName);
                loadedSpriteData.Add(label, loadedFile);
                AddToTextures(content, loadedFile.spriteFile);
            }

            filePath = Path.Combine(content.RootDirectory, "DirectionalImageData");
            filesToLoad = Directory.GetFiles(filePath);

            foreach (var file in filesToLoad)
            {
                string fileName = file.Replace(content.RootDirectory, "");
                string label = Path.GetFileNameWithoutExtension(file);
                var loadedFile = JSONConverter.ConvertJsonToType<SpriteData>(content, fileName);
                loadedDirectionalSpriteData.Add(label, new DirectionalSprites(loadedFile));
                AddToTextures(content, loadedFile.spriteFile);
            }
            

        }

        private void AddToTextures(ContentManager content, string fileName)
        {
            this.content = content;

            if (!textures.ContainsKey(fileName))
            {
                try
                {
                    textures.Add(fileName, content.Load<Texture2D>(fileName));
                }
                catch
                {
                    Debug.Assert(false, $"Could not find {fileName} in the content.mgcb");
                }
            }
        }

        public void SetSpriteBatch(SpriteBatch spriteBatch)
        {
            this.spriteBatch = spriteBatch;
        }

        public ISprite GetSingleSprite(string file)
        {
            Debug.Assert(loadedSpriteData.ContainsKey(file), "Could not find " + file);

            SpriteData spriteData = loadedSpriteData[file];
            return new Sprite(textures[spriteData.spriteFile], spriteBatch, spriteData);
        }

        public TextHandler GetTextHandler()
        {
            return new TextHandler(content, spriteBatch);
        }

        public Rectangle GetSpriteSize(string file)
        {
            Debug.Assert(loadedDirectionalSpriteData.ContainsKey(file)
                || loadedSpriteData.ContainsKey(file), "Could not find " + file);

            if (loadedDirectionalSpriteData.ContainsKey(file))
            {
                return ConvertSpriteDataToRectangle(loadedDirectionalSpriteData[file].SpriteData[0]);
            }
            else
            {
                return ConvertSpriteDataToRectangle(loadedSpriteData[file]);
            }
        }

        private static Rectangle ConvertSpriteDataToRectangle(SpriteData data)
        {
            var width = (int)MathF.Round(data.width / data.pixelsPerUnit);
            var height = (int)MathF.Round(data.height / data.pixelsPerUnit);
            return new Rectangle(0, 0, width, height);
        }

        public ISprite[] GetSpriteGroup(string file)
        {
            Debug.Assert(loadedDirectionalSpriteData.ContainsKey(file), "Could not find " + file);

            DirectionalSprites spriteData = loadedDirectionalSpriteData[file];
            return GetSpriteAnimationGroup(textures[spriteData.SpriteData[0].spriteFile], spriteData);
        }

        private ISprite[] GetSpriteAnimationGroup(Texture2D spritesSheet, DirectionalSprites spriteData)
        {
            ISprite[] sprites = new ISprite[4];
            for (int i = 0; i < TOTAL_DIRECTIONS; i++)
            {
                sprites[i] = new Sprite(spritesSheet, spriteBatch, spriteData.SpriteData[i]);
            }
            return sprites;
        }
    }
}