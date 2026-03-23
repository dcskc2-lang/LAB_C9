using UnityEngine;
using System.IO;

public class SaveSystem : MonoBehaviour
{
    public void SavePlayer()
    {
        PlayerData data = new PlayerData();
        data.playerName = "Dat";
        data.level = 5;
        data.health = 80f;

        string json = JsonUtility.ToJson(data, true);

        File.WriteAllText(Application.persistentDataPath + "/player.json", json);
    }
    public void LoadPlayer()
    {
        string path = Application.persistentDataPath + "/player.json";

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            PlayerData data = JsonUtility.FromJson<PlayerData>(json);

            Debug.Log(data.playerName);
            Debug.Log(data.level);
            Debug.Log(data.health);
        }
    }
}

[System.Serializable]
public class PlayerData
{
    public string playerName;
    public int level;
    public float health;
}