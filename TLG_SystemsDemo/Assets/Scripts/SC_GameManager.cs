using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Singleton
    public static GameManager Instance;

    // Player to spawn
    [SerializeField] private List<string> mSpawnPlayerSceneNames;
    [SerializeField] private GameObject mPlayerPrefab;
    

    private void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }
    }

    void Update()
    {
        if (mSpawnPlayerSceneNames.Contains(SceneManager.GetActiveScene().name) && !FindAnyObjectByType<Player>())
        {
            Transform spawn = GameObject.FindWithTag("PlayerSpawn").transform;
            GameObject player = Instantiate(mPlayerPrefab, spawn.position, spawn.rotation);
        }
    }
}
