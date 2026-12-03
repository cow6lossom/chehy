using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class PlayerScenePersistence : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Rigidbody2D playerRigidbody;

    private void Awake()
    {
        if (player == null)
        {
            return;
        }

        if (playerRigidbody == null)
            playerRigidbody = player.GetComponentInChildren<Rigidbody2D>();

        DontDestroyOnLoad(gameObject);
        DontDestroyOnLoad(player.gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode loadMode)
    {
        PlayerSpawnPoint spawnPoint =
            FindFirstObjectByType<PlayerSpawnPoint>();
        
        if (spawnPoint == null)
            return;

        player.position = spawnPoint.transform.position;

        if (playerRigidbody != null)
        {
            playerRigidbody.linearVelocity = Vector2.zero;
        }
    }
}
