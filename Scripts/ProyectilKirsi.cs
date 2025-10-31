using UnityEngine;

public class ProyectilKirsi : MonoBehaviour
{
    [Header("Configuración del Proyectil")]
    public float velocidad = 8f;
    public float tiempoVida = 3f;
    public float dano = 20f;

    private Rigidbody2D rb;
    private Vector2 direccion;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, tiempoVida);
    }

    void Update()
    {
        // Movimiento constante
        rb.linearVelocity = direccion * velocidad;

        // Rotación visual
        transform.Rotate(0, 0, 360 * Time.deltaTime);
    }

    public void Lanzar(Vector2 dir)
    {
        direccion = dir.normalized;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 💘 Si golpea a la Reina del Amor
        if (collision.CompareTag("Jefa"))
        {
            VidaReina vida = collision.GetComponent<VidaReina>();
            if (vida != null)
            {
                vida.RecibirDanio(1); // cada centella quita una vida
            }
            Destroy(gameObject);
            return;
        }

        // 💥 Si golpea un pétalo
        if (collision.CompareTag("Petalo"))
        {
            Destroy(collision.gameObject);
            Destroy(gameObject);
            return;
        }

        // 💀 Si golpea al Reflejo Oscuro
        if (collision.CompareTag("ReflejoOscuro"))
        {
            EspejoOscuroV2 reflejo = collision.GetComponent<EspejoOscuroV2>();
            if (reflejo != null)
            {
                reflejo.RecibirDaño(1);
            }
            Destroy(gameObject);
            return;
        }

        // 🚫 Si choca con algo más (paredes o suelo, no con el jugador)
        if (!collision.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}
