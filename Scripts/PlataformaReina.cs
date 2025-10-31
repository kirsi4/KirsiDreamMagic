using UnityEngine;

public class PlataformaReina : MonoBehaviour
{
    [Header("Movimiento entre puntos")]
    public Transform puntoA;
    public Transform puntoB;
    public float velocidad = 2f;

    [Header("Configuración de caída")]
    public int cristalesNecesarios = 5;     // 💎 Número de cristales que debe tener Kirsi
    public float retrasoCaida = 1f;         // ⏳ Tiempo antes de caer
    public float gravedadCaida = 2f;        // 🌀 Qué tan rápido cae

    private Vector3 destinoActual;
    private bool haCaido = false;
    private Rigidbody2D rb;
    private MovimientoKirsi kirsi;

    void Start()
    {
        destinoActual = puntoB.position;
        rb = GetComponent<Rigidbody2D>();
        kirsi = FindFirstObjectByType<MovimientoKirsi>();

        if (rb != null)
        {
            rb.isKinematic = true; // al inicio la plataforma se mueve sin gravedad
        }
    }

    void Update()
    {
        // 🧩 Solo se mueve si no ha caído
        if (!haCaido)
        {
            // Mueve la plataforma entre los puntos A y B
            transform.position = Vector3.MoveTowards(transform.position, destinoActual, velocidad * Time.deltaTime);

            if (Vector3.Distance(transform.position, destinoActual) < 0.1f)
            {
                destinoActual = destinoActual == puntoA.position ? puntoB.position : puntoA.position;
            }

            // 💎 Verifica si Kirsi ya recolectó todos los cristales
            if (kirsi != null && kirsi.CristalesRecolectados >= cristalesNecesarios)
            {
                Invoke(nameof(IniciarCaida), retrasoCaida);
                haCaido = true;
            }
        }
    }

    void IniciarCaida()
    {
        if (rb != null)
        {
            rb.isKinematic = false; // activa física
            rb.gravityScale = gravedadCaida;
        }
    }
}
