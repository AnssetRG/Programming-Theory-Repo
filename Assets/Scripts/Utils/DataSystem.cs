using UnityEngine;
using System.IO;
using System;




namespace Utils
{
    public static class DataSystem
    {
        public const string FILE_EXTENSION = ".data";

        private static string GetPath(string fileName) =>
            Path.Combine(Application.persistentDataPath, fileName + FILE_EXTENSION);

        public static bool SaveData<T>(T data, string fileName) where T : class
        {
            try
            {
                string json = JsonUtility.ToJson(data, true);
                File.WriteAllText(GetPath(fileName), json);
                Debug.Log($"Data saved to {GetPath(fileName)}");

                Debug.Log(GetPath(fileName));

                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to save data: {e.Message}");

                return false;
            }
        }

        public static T LoadData<T>(string fileName) where T : class
        {
            string path = GetPath(fileName);

            if (!File.Exists(path))
            {
                Debug.LogWarning("Save file not found. Returning null.");
                return null;
            }

            try
            {
                string json = File.ReadAllText(path);
                T data = JsonUtility.FromJson<T>(json);
                return data;
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to load/parse data: {e.Message}");
                return null;
            }
        }
    }
}