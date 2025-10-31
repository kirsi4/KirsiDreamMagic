using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ReinaMiedo : MonoBehaviour
{
    [Header("Movimiento lateral")]
    public float velocidad = 2f;
    public Transform puntoIzquierda;
    public Transform puntoDerecha;
    private bool moviendoDerecha = true;
    private float escalaOriginalX;

    [Header("Ataque oscuro")]
    public GameObject orbeOscuroPrefab;
    public Transform puntoDisparo;
    public float intervaloLanzamiento = 3f;
    public int maxOrbesActivos = 3;

    [Header("Oscuridad del Miedo")]
    public CanvasGroup oscuridadCanvas;
    public float duracionOscuridad = 3f;
    public float intervaloOscuridad = 10f;

    [Header("Vida y efectos")]
    public int vidas = 3;
    public GameObject fragmentoPrefab;
    public AudioClip sonidoImpacto;
    public AudioClip sonidoMuerte;

    private AudioSource audioSrc;
    private float tiempoSiguienteLanzamiento;
    private float tiempoSiguienteOscuridad;
    private List<GameObject> orbesActivos = new List<GameObject>();

    void Start()
    {
        audioSrc = GetComponent<AudioSource>();
        escalaOriginalX = Mathf.Abs(transform.localScale.x);

        tiempoSiguienteLanzamiento = Time.time + intervaloLanzamiento;
        tiempoSiguienteOscuridad = Time.time + intervaloOscuridad;
    }

    void Update()
    {
        Patrullar();

        // 🌑 Apagar la luz cada cierto tiempo
        if (Time.time >= tiempoSiguienteOscuridad)
        {
            StartCoroutine(ApagarLuz());
            tiempoSiguienteOscuridad = Time.time + intervaloOscuridad;
        }

        // 💀 Lanzamiento de orbes con límite activo
        if (Time.time >= tiempoSiguienteLanzamiento && orbesActivos.Count < maxOrbesActivos)
        {
            LanzarOrbe();
            tiempoSiguienteLanzamiento = Time.time + intervaloLanzamiento;
        }

        // Limpieza de orbes destruidos
        orbesActivos.RemoveAll(o => o == null);
    }

    void Patrullar()
    {
        if (puntoIzquierda == null || puntoDerecha == null)
        {
            Debug.LogWarning("⚠️ Asigna puntoIzquierda y puntoDerecha en el Inspector.");
            return;
        }

        // Movimiento horizontal
        float step = velocidad * Time.deltaTime;
        transform.position += (moviendoDerecha ? Vector3.right : Vector3.left) * step;

        // Voltear sprite
        transform.localScale = new Vector3(moviendoDerecha ? escalaOriginalX : -escalaOriginalX, transform.localScale.y, transform.localScale.z);

        // Cambiar dirección cuando alcanza límites
        if (moviendoDerecha && transform.position.x >= puntoDerecha.position.x)
            moviendoDerecha = false;
        else if (!moviendoDerecha && transform.position.x <= puntoIzquierda.position.x)
            moviendoDerecha = true;
    }

    void LanzarOrbe()
    {
        if (orbeOscuroPrefab == null || puntoDisparo == null) return;

        GameObject nuevoOrbe = Instantiate(orbeOscuroPrefab, puntoDisparo.position, Quaternion.identity);
        orbesActivos.Add(nuevoOrbe);
    }

    public void RecibirDaño()
    {
        vidas--;
        if (sonidoImpacto) audioSrc.PlayOneShot(sonidoImpacto);
        if (vidas <= 0) Morir();
    }

    void Morir()
    {
        if (sonidoMuerte) audioSrc.PlayOneShot(sonidoMuerte);
        Instantiate(fragmentoPrefab, transform.position, Quaternion.identity);
        Destroy(gameObject, 1f);
    }

    IEnumerator ApagarLuz()
    {
        if (oscuridadCanvas == null) yield break;
        oscuridadCanvas.alpha = 1f;
        yield return new WaitForSeconds(duracionOscuridad);
        oscuridadCanvas.alpha = 0f;
    }
}
