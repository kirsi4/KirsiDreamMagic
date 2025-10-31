using UnityEngine;
using System.Collections;

public class MarionetaOscura : MonoBehaviour
{
    [Header("Movimiento y ataque")]
    public float velocidad = 2f;
    public int daño = 1;
    public float tiempoVida = 6f;
    public AudioClip sonidoAtaque;

    private Transform kirsi;
    private Rigidbody2D rb;
    private AudioSource audioSrc;
    private bool haAtacado = false;

    void Start()
    {
        kirsi = GameObject.FindGameObjectWithTag("Player")?.transform;
        rb = GetComponent<Rigidbody2D>();
        audioSrc = GetComponent<AudioSource>();

        // Autodestrucción por seguridad
        Destroy(gameObject, tiempoVida);
    }

    void Update()
    {
        if (kirsi == null || haAtacado) return;

        // 🔁 Movimiento hacia Kirsi
        Vector2 direccion = (kirsi.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(direccion.x * velocidad, rb.linearVelocity.y);

        // 👁️ Voltea hacia Kirsi sin cambiar tamaño
        Vector3 escala = transform.localScale;
        escala.x = direccion.x > 0 ? Mathf.Abs(escala.x) : -Mathf.Abs(escala.x);
        transform.localScale = escala;
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (haAtacado) return;
        if (!col.CompareTag("Player")) return;

        // 🔍 Busca el sistema de vidas en la escena
        SistemaVidas sistema = FindObjectOfType<SistemaVidas>();

        if (sistema != null)
        {
            // 💔 Quitar vida a Kirsi
            sistema.QuitarVida();

            // 🔊 Sonido de ataque
            if (sonidoAtaque && audioSrc)
                audioSrc.PlayOneShot(sonidoAtaque);

            // 🧱 Desactivar colisión para evitar múltiples daños
            haAtacado = true;
            GetComponent<Collider2D>().enabled = false;
            rb.linearVelocity = Vector2.zero;

            // 💨 Pequeño retardo antes de destruir (para evitar frizeo)
            StartCoroutine(DesaparecerSuavemente());
        }
        else
        {
            Debug.LogWarning("⚠️ No se encontró ningún SistemaVidas en la escena.");
        }
    }

    IEnumerator DesaparecerSuavemente()
    {
        yield return new WaitForSeconds(0.3f);
        Destroy(gameObject);
    }
}
