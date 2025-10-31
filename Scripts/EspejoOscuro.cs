using UnityEngine;
using System.Collections.Generic;

public class EspejoOscuroV2 : MonoBehaviour
{
    [Header("Referencias")]
    public Transform kirsi;                 // Referencia a Kirsi
    public GameObject efectoAparicion;      // Partículas al aparecer
    public GameObject efectoDesaparicion;   // Partículas al desaparecer

    [Header("Movimiento Reflejado")]
    public float retardo = 1.2f;            // Retraso en segundos
    public float distanciaInicial = 4f;     // Posición inicial respecto a Kirsi
    public float velocidadAparicion = 3f;   // Duración entre aparición y desaparición

    [Header("Vida")]
    public int vida = 3;
    public GameObject efectoMuerte;         // Efecto al morir

    private Queue<Vector3> historial = new Queue<Vector3>();
    private float tiempoAcumulado = 0f;
    private float tiempoVisible = 0f;
    private SpriteRenderer sr;
    private bool visible = true;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        if (sr == null)
        {
            Debug.LogWarning("⚠️ Falta SpriteRenderer en EspejoOscuro");
            return;
        }

        sr.color = new Color(0.5f, 0.5f, 0.9f, 0.7f); // tono azul translúcido

        if (kirsi != null)
        {
            transform.position = kirsi.position + new Vector3(-distanciaInicial, 0, 0);
        }

        if (efectoAparicion)
            Instantiate(efectoAparicion, transform.position, Quaternion.identity);
    }

    void Update()
    {
        if (kirsi == null || sr == null) return;

        // Registrar posición de Kirsi
        tiempoAcumulado += Time.deltaTime;
        historial.Enqueue(kirsi.position);

        // Movimiento reflejado con retardo
        if (tiempoAcumulado >= retardo && historial.Count > 0)
        {
            tiempoAcumulado = 0f;
            Vector3 posKirsiPasado = historial.Dequeue();
            float distanciaEje = kirsi.position.x - transform.position.x;
            Vector3 nuevaPos = new Vector3(posKirsiPasado.x - distanciaEje * 2, posKirsiPasado.y, transform.position.z);
            transform.position = nuevaPos;
        }

        // Flip espejo
        SpriteRenderer srKirsi = kirsi.GetComponent<SpriteRenderer>();
        if (srKirsi != null)
            sr.flipX = !srKirsi.flipX;

        // Ciclo de aparición/desaparición
        tiempoVisible += Time.deltaTime;
        if (tiempoVisible >= velocidadAparicion)
        {
            visible = !visible;
            sr.enabled = visible;
            tiempoVisible = 0f;

            if (visible && efectoAparicion)
                Instantiate(efectoAparicion, transform.position, Quaternion.identity);
            else if (!visible && efectoDesaparicion)
                Instantiate(efectoDesaparicion, transform.position, Quaternion.identity);
        }
    }

    // 💥 Cuando recibe impacto del disparo de Kirsi
    public void RecibirDaño(int cantidad)
    {
        vida -= cantidad;
        if (vida <= 0)
        {
            Muerte();
        }
        else
        {
            // Parpadea brevemente
            StartCoroutine(DañoVisual());
        }
    }

    System.Collections.IEnumerator DañoVisual()
    {
        Color original = sr.color;
        sr.color = Color.red;
        yield return new WaitForSeconds(0.15f);
        sr.color = original;
    }

    void Muerte()
    {
        if (efectoMuerte)
            Instantiate(efectoMuerte, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
