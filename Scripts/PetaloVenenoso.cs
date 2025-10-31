using UnityEngine;

public class PetaloVenenoso : MonoBehaviour
{
    [Header("Comportamiento del Pétalo")]
    public float velocidadRotacion = 200f;
    public float tiempoVida = 5f;
    public float dano = 10f;
    public GameObject efectoImpacto; // partículas o brillo al destruirse

    private void Start()
    {
        // Se autodestruye después de cierto tiempo
        Destroy(gameObject, tiempoVida);
    }

    private void Update()
    {
        // 🌸 Gira el pétalo mientras vuela
        transform.Rotate(0, 0, velocidadRotacion * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Si toca a Kirsi
        if (collision.CompareTag("Player"))
        {
            // Si tu personaje tiene método RecibirDanio
            MovimientoKirsi kirsi = collision.GetComponent<MovimientoKirsi>();
            if (kirsi != null)
            {
                kirsi.RecibirDanio(dano);
            }

            // Efecto visual al impacto
            if (efectoImpacto != null)
                Instantiate(efectoImpacto, transform.position, Quaternion.identity);

            Destroy(gameObject);
        }

        // Si choca con ataque de Kirsi (por ejemplo centella mágica)
        if (collision.CompareTag("AtaqueJugador"))
        {
            if (efectoImpacto != null)
                Instantiate(efectoImpacto, transform.position, Quaternion.identity);

            Destroy(gameObject);
        }

        // Si toca el suelo u otro obstáculo
        if (collision.CompareTag("Suelo"))
        {
            Destroy(gameObject);
        }
    }
}
