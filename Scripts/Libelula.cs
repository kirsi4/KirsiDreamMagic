using UnityEngine;

public class Libelula : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 2f;
    public float amplitudZigzag = 1.5f;
    public float frecuencia = 2f;
    private float direccion = 1;
    private Vector3 posicionInicial;

    [Header("Tiempo robado")]
    public int segundosARobar = 5;

    [Header("Efectos de sonido")]
    public AudioClip sonidoRoboTiempo; // 🪰 Sonido al tocar a Kirsi
    [Range(0f, 1f)] public float volumen = 1f;

    private Temporizador temporizador;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        posicionInicial = transform.position;
        temporizador = FindFirstObjectByType<Temporizador>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Movimiento en zigzag
        float x = transform.position.x + velocidad * direccion * Time.deltaTime;
        float y = posicionInicial.y + Mathf.Sin(Time.time * frecuencia) * amplitudZigzag;
        transform.position = new Vector3(x, y, transform.position.z);

        // Cambia dirección al llegar a bordes invisibles
        if (x > posicionInicial.x + 3f) direccion = -1;
        if (x < posicionInicial.x - 3f) direccion = 1;

        // Voltea sprite según dirección
        spriteRenderer.flipX = direccion < 0;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // ⏳ Resta tiempo al jugador
            if (temporizador != null)
                temporizador.RestarTiempo(segundosARobar);

            // 🔊 Reproduce sonido sin cortarse al destruir el objeto
            if (sonidoRoboTiempo != null)
                AudioSource.PlayClipAtPoint(sonidoRoboTiempo, transform.position, volumen);

            // 💨 Efecto de desaparición
            Destroy(gameObject);
        }
    }
}
