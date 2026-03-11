using Microsoft.Xna.Framework.Content;
using Newtonsoft.Json;
using System.Diagnostics;
using System.IO;

namespace NotAnotherClone
{
    public class JSONConverter
    {
        public static T ConvertJsonToType<T>(ContentManager content, string fileName)
        {
            var filePath = Path.Join(new string[] { content.RootDirectory, fileName });

            using StreamReader reader = new StreamReader(filePath);
            var jsonData = reader.ReadToEnd();
            if (JsonConvert.DeserializeObject<T>(jsonData) is T convertedData)
            {
                return convertedData;
            }
            else
            {
                Debug.WriteLine("ERROR HAS OCCURED READING IN FILE " + filePath + " AS " + typeof(T));
                return default;
            }
        }

        public static void ConvertTypeToJson<T>(ContentManager content, T obj, string outputFileName)
        {
            var filePath = Path.Combine(content.RootDirectory, "ImageData", outputFileName + ".json");

            Debug.WriteLine(filePath);

            using StreamWriter writer = File.CreateText(filePath);
            var jsonData = JsonConvert.SerializeObject(obj);
            writer.WriteLine(jsonData);
            writer.Close();
        }
    }
}