using UnityEngine;

public class StopSpawnerOnEnter : MonoBehaviour
{
    [SerializeField] private SpawnEnemy spawner;
    [SerializeField] private bool resumeOnExit = false;

    private void Awake()
    {
      
        if (spawner == null)
        {
            spawner = FindFirstObjectByType< SpawnEnemy >();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && spawner != null)
        {
            spawner.isSpawning = false;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (resumeOnExit && other.CompareTag("Player") && spawner != null)
        {
            spawner.isSpawning = true;
        }
    }
}
