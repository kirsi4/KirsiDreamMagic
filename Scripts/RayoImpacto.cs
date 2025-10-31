using UnityEngine;

public class RayoImpacto : MonoBehaviour
{
    public float duracion = 0.5f;

    void Start()
    {
        Destroy(gameObject, duracion);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Jugador"))
        {
            SistemaVidas sistema = FindObjectOfType<SistemaVidas>();
            if (sistema != null)
            {
                sistema.QuitarVida();
                Debug.Log("⚡ Kirsi fue alcanzada por un rayo y perdió una vida");
            }
        }
    }
}
