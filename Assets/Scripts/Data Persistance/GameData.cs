using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameData
{
    public bool freshStart;
    public int currentScene;
    public int lastScene;
    public List<string> itemsCollected;
    public List<string> runesCollected;

    public GameData()
    {
        freshStart = true;
        currentScene = 0;
        lastScene = 0;
        itemsCollected = new List<string>();
        runesCollected = new List<string>();
    }
}
