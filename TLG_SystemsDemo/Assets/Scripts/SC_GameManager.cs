using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Singleton
    public static GameManager Instance;

    // Player to spawn
    [SerializeField] private string mSpawnPlayerSceneName;
    [SerializeField] private GameObject mPlayerPrefab;
    

    private void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }
    }

    void Update()
    {
        if (SceneManager.GetActiveScene().name == mSpawnPlayerSceneName && !FindAnyObjectByType<Player>())
        {
            Transform spawn = GameObject.FindWithTag("PlayerSpawn").transform;
            GameObject player = Instantiate(mPlayerPrefab, spawn.position, spawn.rotation);
        }
    }
}
