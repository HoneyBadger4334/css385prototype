using UnityEngine;
using System.IO;
using System.Collections.Generic;

public static class SaveSystem
{
    private static SaveData _saveData = new SaveData();

    [System.Serializable]
    public struct SaveData
    {
        public PlayerSaveData PlayerData;
        public int CoinCount; // tracks coin count
        public List<string> CollectedCoins; // keeps track of actual coins collected
    }

    private static string SavePath => Path.Combine(Application.persistentDataPath, "save.json");

    public static void Save()
    {
        if (PlayerMovement.Instance == null) return;

        PlayerMovement.Instance.Save(ref _saveData.PlayerData);
        if (PlayerMovement.Instance.coinmanager1 != null)
            _saveData.CoinCount = PlayerMovement.Instance.coinmanager1.coinCount;

        string json = JsonUtility.ToJson(_saveData, true);
        File.WriteAllText(SavePath, json);
        Debug.Log($"Game saved to {SavePath}");
    }

    public static void Load()
    {
        if (!File.Exists(SavePath))
        {
            _saveData.CollectedCoins = new List<string>();
            return;
        }

        string json = File.ReadAllText(SavePath);
        _saveData = JsonUtility.FromJson<SaveData>(json);

        if (PlayerMovement.Instance != null)
        {
            PlayerMovement.Instance.Load(_saveData.PlayerData);

            if (PlayerMovement.Instance.coinmanager1 != null)
                PlayerMovement.Instance.coinmanager1.coinCount = _saveData.CoinCount;
        }

        // remove already collected coins once loaded
        RemoveCollectedCoins();
    }

    public static void AddCollectedCoin(string coinID)
    {
        if (_saveData.CollectedCoins == null)
            _saveData.CollectedCoins = new List<string>();

        if (!_saveData.CollectedCoins.Contains(coinID))
            _saveData.CollectedCoins.Add(coinID);
    }

    private static void RemoveCollectedCoins()
    {
        Coin[] allCoins = Object.FindObjectsByType<Coin>(FindObjectsSortMode.None);
        foreach (Coin coin in allCoins)
        {
            if (_saveData.CollectedCoins != null && _saveData.CollectedCoins.Contains(coin.coinID))
            {
                Object.Destroy(coin.gameObject);
            }
        }
    }
}