using UnityEngine;

public class SpawnPointController : MonoBehaviour, IDataPersistance
{
    [Header ("Spawn Point Settings")]
    [SerializeField] private int sceneSpawn;
    [SerializeField] private GameObject player;
    
    private DataPersistanceManager dataPersistanceManager;
    private int lastScene;

    void Start()
    {
        dataPersistanceManager = GetComponentInParent<DataPersistanceManager>();

        dataPersistanceManager.SaveGame();

        if (sceneSpawn == lastScene)
        {
            player.transform.position = transform.position;
        }
    }

    public void LoadData(GameData data)
    {
        lastScene = data.lastScene;
    }

    public void SaveData(GameData data) { }
}
