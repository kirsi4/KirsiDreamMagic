using UnityEngine;

public class Trampolin : MonoBehaviour
{
    [Header("Configuración")]
    public float fuerzaSalto = 12f;       // 💥 Fuerza de impulso
    public AudioClip sonidoSalto;         // 🔊 Sonido opcional
    public Animator animador;             // 🎞️ Animación de resorte

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) // Kirsi debe tener este tag
        {
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f); // resetea velocidad Y
                rb.AddForce(Vector2.up * fuerzaSalto, ForceMode2D.Impulse);
            }

            // 🎞️ Activa animación de compresión o salto
            if (animador != null)
                animador.SetTrigger("Saltar");

            // 🔊 Reproduce sonido si existe
            if (sonidoSalto != null && audioSource != null)
                audioSource.PlayOneShot(sonidoSalto);
        }
    }
}
