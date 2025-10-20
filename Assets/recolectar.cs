using UnityEngine;

public class FallingCircle : MonoBehaviour
{
    [Header("Efecto de Explosión")]
    public GameObject explosionEffect; // Opcional: prefab de partículas
    public float explosionDuration = 0.5f;
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Si choca con el jugador
        if (collision.gameObject.CompareTag("Player"))
        {
            Explode();
        }
    }
    
    void Explode()
    {
        // Crear efecto de explosión si existe
        if (explosionEffect != null)
        {
            GameObject explosion = Instantiate(explosionEffect, transform.position, Quaternion.identity);
            Destroy(explosion, explosionDuration);
        }
        
        // Destruir el círculo
        Destroy(gameObject);
    }
    
    // Opcional: destruir si cae fuera de la pantalla
    void OnBecameInvisible()
    {
        Destroy(gameObject, 2f);
    }
}