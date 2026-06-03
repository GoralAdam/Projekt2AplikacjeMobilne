using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    public GameObject fallingObjectPrefab;
    public float spawnInterval = 1f;
    public float spawnWidth = 8f; // How far left/right objects can spawn

    void Start()
    {
        InvokeRepeating(nameof(SpawnObject), 0.5f, spawnInterval);
    }

    void SpawnObject()
    {
        // Don't spawn if the game is over
        if (Time.timeScale == 0) return;

        float randomX = Random.Range(-spawnWidth, spawnWidth);
        Vector3 spawnPos = new Vector3(randomX, transform.position.y, transform.position.z);
        
        Instantiate(fallingObjectPrefab, spawnPos, Quaternion.identity);
    }
}