using UnityEngine;

public class ProyectilToxico : MonoBehaviour
{
    public float velocidad = 5f;
    public float duracion = 4f;
    private Vector2 direccion;

    void Start()
    {
        Destroy(gameObject, duracion);
    }

    public void Disparar(Vector2 dir)
    {
        direccion = dir.normalized;
    }

    void Update()
    {
        transform.Translate(direccion * velocidad * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Jugador"))
        {
            // 🩸 Daña a Kirsi
            SistemaVidas vidas = other.GetComponent<SistemaVidas>();
            if (vidas != null)
            {
                vidas.QuitarVida();
                Debug.Log("Kirsi recibió daño 💔");
            }

            Destroy(gameObject);
        }

        if (other.CompareTag("Suelo"))
        {
            Destroy(gameObject);
        }
    }
}
