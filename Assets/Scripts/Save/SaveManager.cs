using System.IO;
using UnityEngine;
using ShadowEscape.Core;

namespace ShadowEscape.Save
{
    public class SaveManager : Singleton<SaveManager>
    {
        private string SavePath => Path.Combine(Application.persistentDataPath, "savefile.json");
        
        public SaveData CurrentSaveData { get; private set; }

        protected override void Awake()
        {
            base.Awake();
            CurrentSaveData = new SaveData();
        }

        public void SaveGame()
        {
            // In a real game, you would gather data from PlayerStats, Inventory, etc.
            // For now, we just serialize the CurrentSaveData object.
            
            string json = JsonUtility.ToJson(CurrentSaveData, true);
            File.WriteAllText(SavePath, json);
            Debug.Log($"Game Saved to {SavePath}");
            
            EventBus.Publish(new GameSavedEvent());
        }

        public bool LoadGame()
        {
            if (File.Exists(SavePath))
            {
                string json = File.ReadAllText(SavePath);
                CurrentSaveData = JsonUtility.FromJson<SaveData>(json);
                Debug.Log($"Game Loaded from {SavePath}");
                
                // In a real game, you would distribute this data back to PlayerStats, Inventory, etc.
                EventBus.Publish(new GameLoadedEvent());
                return true;
            }

            Debug.LogWarning("No save file found.");
            return false;
        }

        public void DeleteSave()
        {
            if (File.Exists(SavePath))
            {
                File.Delete(SavePath);
                CurrentSaveData = new SaveData();
                Debug.Log("Save file deleted.");
            }
        }
    }

    public struct GameSavedEvent { }
    public struct GameLoadedEvent { }
}
