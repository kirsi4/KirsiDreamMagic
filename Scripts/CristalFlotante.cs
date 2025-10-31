using UnityEngine;

public class CristalFlotante : MonoBehaviour
{
    [Header("Movimiento Flotante")]
    public float amplitud = 0.3f;
    public float velocidad = 2f;
    private Vector3 posicionInicial;

    [Header("Efectos de Sonido")]
    public AudioClip sonidoRecoleccion;
    private bool recogido = false;

    void Start()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
        if (!recogido)
        {
            transform.position = posicionInicial + new Vector3(0, Mathf.Sin(Time.time * velocidad) * amplitud, 0);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (recogido) return;
        if (!other.CompareTag("Player")) return;

        recogido = true;

        // 🎧 Crear objeto temporal solo para reproducir el sonido
        if (sonidoRecoleccion != null)
        {
            AudioSource.PlayClipAtPoint(sonidoRecoleccion, transform.position, 1f);
        }

        // 💫 (Opcional) puedes poner partículas aquí si quieres
        // Instantiate(particulasCristal, transform.position, Quaternion.identity);

        // 🕒 Destruir el cristal tras 0.1 segundos (deja sonar el audio)
        Destroy(gameObject, 0.1f);
    }
}
