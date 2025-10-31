using UnityEngine;

public class ReinaDelAmor : MonoBehaviour
{
    [Header("Configuración General")]
    public float vidaMaxima = 100f;
    private float vidaActual;

    [Header("Movimiento")]
    public float amplitudMovimiento = 0.5f; // movimiento vertical suave
    public float velocidadMovimiento = 2f;
    private Vector3 posicionInicial;

    [Header("Ataque de Pétalos")]
    public GameObject prefabPetalo;
    public Transform puntoDisparo;
    public float fuerzaPetalo = 5f;
    public float intervaloAtaque = 3f;

    [Header("Detección del Jugador")]
    public Transform jugador;
    public float rangoDeteccion = 10f;

    [Header("Referencias")]
    public Animator anim;
    public AudioClip sonidoAtaque;
    public AudioClip sonidoMuerte;
    private AudioSource audioSrc;

    private bool jugadorDetectado = false;
    private float tiempoSiguienteAtaque = 0f;

    void Start()
    {
        vidaActual = vidaMaxima;
        posicionInicial = transform.position;
        audioSrc = GetComponent<AudioSource>();
    }

    void Update()
    {
        DetectarJugador();
        MovimientoLeve();

        if (jugadorDetectado && Time.time >= tiempoSiguienteAtaque)
        {
            Atacar();
            tiempoSiguienteAtaque = Time.time + intervaloAtaque;
        }
    }

    // 🌹 Movimiento suave flotante
    void MovimientoLeve()
    {
        transform.position = new Vector3(
            posicionInicial.x,
            posicionInicial.y + Mathf.Sin(Time.time * velocidadMovimiento) * amplitudMovimiento,
            transform.position.z
        );
    }

    // 💗 Detecta si Kirsi está cerca
    void DetectarJugador()
    {
        if (jugador == null) return;
        float distancia = Vector2.Distance(transform.position, jugador.position);
        jugadorDetectado = distancia <= rangoDeteccion;
    }

    // 🌸 Ataque principal: lanzar pétalos venenosos
    void Atacar()
    {
        if (anim != null) anim.SetTrigger("Atacar");

        if (prefabPetalo != null && puntoDisparo != null && jugador != null)
        {
            GameObject petalo = Instantiate(prefabPetalo, puntoDisparo.position, Quaternion.identity);
            Rigidbody2D rb = petalo.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                Vector2 direccion = (jugador.position - puntoDisparo.position).normalized;
                rb.linearVelocity = direccion * fuerzaPetalo;
            }
        }

        if (audioSrc && sonidoAtaque)
            audioSrc.PlayOneShot(sonidoAtaque);
    }

    // 💔 Recibir daño desde proyectiles del jugador
    public void RecibirDanio(float cantidad)
    {
        vidaActual -= cantidad;

        if (vidaActual <= 0)
        {
            Morir();
        }
        else if (anim != null)
        {
            anim.SetTrigger("Dañada");
        }
    }

    // 🕯️ Muerte de la Reina
    // 🕯️ Muerte de la Reina
void Morir()
{
    Debug.Log("👑 Reina del Amor derrotada — Nivel completado");

    if (anim != null)
        anim.SetTrigger("Morir");

    if (audioSrc && sonidoMuerte)
        audioSrc.PlayOneShot(sonidoMuerte);

    // 💾 Guardar checkpoint (nivel 3)
    if (ControlNiveles.instancia != null)
    {
        ControlNiveles.instancia.ultimoCheckpoint = 3;
        PlayerPrefs.SetInt("ultimoCheckpoint", 3);
        PlayerPrefs.Save();

        // ⚡ Importante: NO destruyas el objeto antes de cambiar de escena
        StartCoroutine(CargarSiguienteNivel());
    }
    else
    {
        Debug.LogWarning("⚠️ No se encontró ControlNiveles en la escena.");
    }
}

// 🌸 Corrutina de transición al siguiente nivel
System.Collections.IEnumerator CargarSiguienteNivel()
{
    yield return new WaitForSeconds(3f); // tiempo para ver animación

    // 🌀 Cargar siguiente nivel de forma segura
    ControlNiveles.instancia.CompletarNivel("Nivel3");

    // 🔥 Ahora sí destruir después del cambio
    Destroy(gameObject);
}


}
