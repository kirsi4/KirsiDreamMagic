using UnityEngine;

public class OrbeOscuro : MonoBehaviour
{
    [Header("Movimiento del orbe")]
    public float velocidadHorizontal = 2.5f;   // velocidad del rodado
    public float gravedad = 2f;
    public GameObject marionetaPrefab;
    public GameObject efectoInvocacion;
    public AudioClip sonidoInvocacion;

    private Rigidbody2D rb;
    private AudioSource audioSrc;
    private bool impactoHecho = false;

    // 🔁 Alterna direcciones globalmente (izq / der)
    private static bool lanzarDerecha = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSrc = GetComponent<AudioSource>();

        rb.gravityScale = gravedad;
        rb.freezeRotation = true;

        // Dirección alternada (no aleatoria)
        float direccion = lanzarDerecha ? 1f : -1f;
        lanzarDerecha = !lanzarDerecha;

        // Impulso inicial horizontal
        rb.linearVelocity = new Vector2(direccion * velocidadHorizontal, 0);

        Destroy(gameObject, 8f); // seguridad
    }

    void FixedUpdate()
    {
        // Mantiene rodado constante si está sobre superficie
        if (Mathf.Abs(rb.linearVelocity.y) < 0.1f)
        {
            Vector2 vel = rb.linearVelocity;
            vel.x = Mathf.Sign(vel.x) * velocidadHorizontal;
            rb.linearVelocity = vel;
        }
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        // Evitar colisiones con la Reina u otros orbes
        if (col.gameObject.CompareTag("Enemy") || impactoHecho) return;

        // Solo reaccionar a suelo/plataformas
        if (col.gameObject.layer == LayerMask.NameToLayer("Default") || col.gameObject.CompareTag("Ground"))
        {
            impactoHecho = true;
            Vector3 puntoImpacto = col.contacts[0].point;
            Vector3 posSpawn = puntoImpacto + Vector3.up * 0.3f;

            // 💀 Invocar marioneta
            if (marionetaPrefab)
                Instantiate(marionetaPrefab, posSpawn, Quaternion.identity);

            // 🌫️ Efecto de humo
            if (efectoInvocacion)
                Instantiate(efectoInvocacion, posSpawn, Quaternion.identity);

            // 🔊 Sonido
            if (sonidoInvocacion && audioSrc)
                audioSrc.PlayOneShot(sonidoInvocacion);

            Destroy(gameObject);
        }
    }
}
