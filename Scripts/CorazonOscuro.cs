using UnityEngine;

public class CorazonOscuro : MonoBehaviour
{
    public float velocidad = 3f;
    public float tiempoVida = 5f;
    private Transform kirsi;
    private Rigidbody2D rb;

    void Start()
    {
        kirsi = GameObject.FindGameObjectWithTag("Player")?.transform;
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, tiempoVida);
    }

    void Update()
    {
        if (kirsi == null) return;

        Vector2 direccion = (kirsi.position - transform.position).normalized;
        rb.linearVelocity = direccion * velocidad;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Busca el script de vidas directamente
            SistemaVidas vidas = collision.GetComponent<SistemaVidas>();

            if (vidas == null)
                vidas = GameObject.FindObjectOfType<SistemaVidas>(); // respaldo

            if (vidas != null)
            {
                vidas.QuitarVida();
                Debug.Log("💔 Kirsi recibió daño del corazón oscuro");
            }

            Destroy(gameObject);
        }

        if (collision.CompareTag("Suelo"))
        {
            Destroy(gameObject);
        }
    }
}
