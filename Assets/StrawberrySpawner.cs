using UnityEngine;

public class StrawberrySpawner : MonoBehaviour
{
    [Header("Configuración de Spawn")]
    public GameObject strawberryPrefab; // El prefab de la fresa
    public float spawnInterval = 2f; // Cada cuánto tiempo aparece una fresa
    public float spawnHeight = 10f; // Altura desde donde caen
    public float spawnRangeX = 8f; // Rango horizontal de aparición
    
    private float spawnTimer = 0f;
    
    void Update()
    {
        spawnTimer += Time.deltaTime;
        
        if (spawnTimer >= spawnInterval)
        {
            SpawnStrawberry();
            spawnTimer = 0f;
        }
    }
    
    void SpawnStrawberry()
    {
        // Posición aleatoria en X, pero siempre a la misma altura
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        Vector3 spawnPosition = new Vector3(randomX, spawnHeight, 0f);
        
        // Crear la fresa
        Instantiate(strawberryPrefab, spawnPosition, Quaternion.identity);
    }
}
