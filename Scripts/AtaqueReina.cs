using UnityEngine;

public class AtaqueReina : MonoBehaviour
{
    [Header("Configuración de Ataque")]
    public GameObject prefabPetalo;
    public Transform puntoDisparo;
    public float intervaloAtaque = 2.5f;
    public float fuerzaPetalo = 6f;
    public float rango = 10f;

    private Transform kirsi;
    private float tiempoProximoAtaque;

    void Start()
    {
        kirsi = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    void Update()
    {
        if (kirsi == null) return;

        float distancia = Vector2.Distance(transform.position, kirsi.position);
        if (distancia <= rango && Time.time >= tiempoProximoAtaque)
        {
            Disparar();
            tiempoProximoAtaque = Time.time + intervaloAtaque;
        }
    }

    void Disparar()
    {
        if (prefabPetalo == null || puntoDisparo == null) return;

        GameObject petalo = Instantiate(prefabPetalo, puntoDisparo.position, Quaternion.identity);
        Rigidbody2D rb = petalo.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            Vector2 direccion = (kirsi.position - puntoDisparo.position).normalized;
            rb.linearVelocity = direccion * fuerzaPetalo;
        }
    }
}
