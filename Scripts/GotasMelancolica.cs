using UnityEngine;

public class GotaMelancolica : MonoBehaviour
{
    public float duracionEfecto = 2f;  // Tiempo que dura el efecto en Kirsi
    public AudioClip sonidoGota;       // Sonido al tocar a Kirsi
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        Destroy(gameObject, 5f); // la gota desaparece si no toca nada
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) // Asegúrate de que Kirsi tenga el tag "Player"
        {
            MovimientoKirsi kirsi = other.GetComponent<MovimientoKirsi>();
            if (kirsi != null)
            {
                kirsi.RalentizarTemporalmente(duracionEfecto);
            }

            if (sonidoGota && audioSource)
                audioSource.PlayOneShot(sonidoGota);

            Destroy(gameObject);
        }
    }
}
