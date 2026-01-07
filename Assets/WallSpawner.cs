using UnityEngine;

public class WallSpawner : MonoBehaviour
{
    public GameObject pipeSetPrefab;
    public float spawnRate = 2f;
    public float minY = -1.5f;
    public float maxY = 1.5f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnPipeSet), 1f, spawnRate);
    }

    void SpawnPipeSet()
    {
        if (pipeSetPrefab == null)
        {
            Debug.LogError("PipeSet Prefab bağlanmadı!");
            return;
        }

        float randomY = Random.Range(minY, maxY);
        Vector3 spawnPos = new Vector3(10f, randomY, 0f);

        Instantiate(pipeSetPrefab, spawnPos, Quaternion.identity);
    }
}
