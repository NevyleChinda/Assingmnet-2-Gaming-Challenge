using System.IO;
using System.Text.Json;

/*
 * Name: Nevyle Chinda
 * Filename: DataManager.cs
 * Date: 2026-12-11
 * Description: The only class that reads and writes files. It loads the action and consequence
 *              lists from JSON files and (later) saves and loads the game progress.
 */


namespace Assingmnet_2_Gaming_Challenge
{
    /// <summary>
    /// Handles all file access for the application.
    /// </summary>
    internal class DataManager
    {
        // JSON settings used for every file: 
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        /// <summary>
        /// The Data folder that sits next to the program's .exe file.
        /// </summary>
        private static string DataFolder
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data"); }
        }

        /// <summary>
        /// Loads a list of actions or consequences from a JSON file in the Data folder.
        /// </summary>
        public List<RatedItem> LoadRatedItems(string fileName)
        {
            string json = File.ReadAllText(Path.Combine(DataFolder, fileName));
            List<RatedItem>? items = JsonSerializer.Deserialize<List<RatedItem>>(json, JsonOptions);

            if (items == null || items.Count == 0)
            {
                throw new InvalidDataException($"{fileName} does not contain any entries.");
            }

            return items;
        }

        /// <summary>
        /// Saves the game to a JSON file.
        /// </summary>
        public void SaveGame(string path, GameData data)
        {
            File.WriteAllText(path, JsonSerializer.Serialize(data, JsonOptions));
        }

        /// <summary>
        /// Loads a saved game from a JSON file.
        /// </summary>
        public GameData LoadGame(string path)
        {
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<GameData>(json, JsonOptions)
                   ?? throw new InvalidDataException("The save file is empty.");
        }
    }
}