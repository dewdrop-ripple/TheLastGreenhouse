using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject mPlayerPrefab;

    void Update()
    {
        if (!FindAnyObjectByType<Player>())
        {
            Transform spawn = GameObject.FindWithTag("PlayerSpawn").transform;
            GameObject player = Instantiate(mPlayerPrefab, spawn.position, spawn.rotation);
        }
    }
}
