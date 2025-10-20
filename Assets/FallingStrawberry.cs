using UnityEngine;

public class FallingStrawberry : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Si choca con el jugador
        if (collision.gameObject.CompareTag("Player"))
        {
            // Destruir la fresa
            Destroy(gameObject);
        }
    }
    
    // Destruir si cae fuera de la pantalla
    void OnBecameInvisible()
    {
        Destroy(gameObject, 2f);
    }
}
