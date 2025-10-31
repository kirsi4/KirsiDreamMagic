using UnityEngine;
using TMPro;
using System.Collections; // 👈 Agrega esta línea


public class MovimientoKirsi : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float velocidad = 5f;
    public float salto = 7f;
    public float velocidadEscalada = 3f;

    [Header("Efectos Mágicos")]
    public GameObject particulasCristal;
    public AudioClip sonidoCristal;

    [Header("Ataque Mágico")]
    public GameObject prefabProyectil;
    public Transform puntoDisparo;
    public AudioClip sonidoAtaque;
    public float tiempoEntreDisparos = 0.5f;
    private float tiempoUltimoDisparo = 0f;

    [Header("UI")]
    public TMP_Text contadorCristales;

    [Header("Detección de Suelo (Raycast)")]
    public Transform detectorSuelo; // 👣 Arrastra tu objeto DetectorSuelo
    public float distanciaSuelo = 0.1f;
    public LayerMask capaSuelo;

    private Rigidbody2D rb;
    private bool enEscalera = false;
    private Animator animator;
    private SistemaVidas sistemaVidas;
    private AudioSource audioSource;
    private SpriteRenderer sprite;
    private int cristales = 0;
   private Vector3 puntoDeInicio;



    public int CristalesRecolectados => cristales;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        sprite = GetComponent<SpriteRenderer>();
        sistemaVidas = FindFirstObjectByType<SistemaVidas>();
        puntoDeInicio = transform.position;


        if (contadorCristales != null)
            contadorCristales.text = "Cristales: 0/5";
    }

    void Update()
    {
        float mov = Input.GetAxis("Horizontal");
        bool tocandoSuelo = EnSuelo();



        // 🔁 Movimiento lateral
        rb.linearVelocity = new Vector2(mov * velocidad, rb.linearVelocity.y);
        animator.SetFloat("Velocidad", Mathf.Abs(mov));

        // 🔄 Voltear sprite sin alterar escala
        if (mov != 0)
            sprite.flipX = mov < 0;

        // 🪄 Salto
        if (Input.GetButtonDown("Jump") && tocandoSuelo && !enEscalera)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, salto);
            animator.SetBool("Saltando", true);
        }

        // 🎯 Ataque mágico
        if (Input.GetKeyDown(KeyCode.F) && Time.time >= tiempoUltimoDisparo + tiempoEntreDisparos)
        {
            Disparar();
            tiempoUltimoDisparo = Time.time;
        }

        // 🧗 Escalera
        if (enEscalera)
        {
            float movVertical = Input.GetAxis("Vertical");
            rb.gravityScale = 0;
            rb.linearVelocity = new Vector2(mov * velocidad, movVertical * velocidadEscalada);
            animator.SetBool("Subiendo", Mathf.Abs(movVertical) > 0.1f);
            animator.SetBool("Saltando", false);
        }
        else
        {
            rb.gravityScale = 2;
            animator.SetBool("Subiendo", false);
            animator.SetBool("Saltando", !tocandoSuelo);
        }
    }

    // 👣 Detección de suelo con raycast
    private bool EnSuelo()
    {
        RaycastHit2D hit = Physics2D.Raycast(detectorSuelo.position, Vector2.down, distanciaSuelo, capaSuelo);

        // 💡 Dibuja el rayo visible en modo “Scene”
        Color colorRayo = hit.collider != null ? Color.green : Color.red;
        Debug.DrawRay(detectorSuelo.position, Vector2.down * distanciaSuelo, colorRayo);

        return hit.collider != null;
    }

    private void Disparar()
    {
        if (prefabProyectil == null || puntoDisparo == null)
        {
            Debug.LogWarning("⚠️ Falta prefabProyectil o puntoDisparo");
            return;
        }

        GameObject nuevo = Instantiate(prefabProyectil, puntoDisparo.position, Quaternion.identity);
        ProyectilKirsi proyectil = nuevo.GetComponent<ProyectilKirsi>();
        Vector2 direccion = sprite.flipX ? Vector2.left : Vector2.right;
        proyectil.Lanzar(direccion);

        if (audioSource && sonidoAtaque)
            audioSource.PlayOneShot(sonidoAtaque);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 💎 Recolección de cristales
        if (other.CompareTag("Cristal"))
        {
            cristales++;
            if (particulasCristal)
                Instantiate(particulasCristal, other.transform.position, Quaternion.identity);
            if (audioSource && sonidoCristal)
                audioSource.PlayOneShot(sonidoCristal);
            if (contadorCristales)
                contadorCristales.text = $"Cristales: {cristales}/5";
            Destroy(other.gameObject);
        }

        // 🧗 Escalera
        if (other.CompareTag("Escalera"))
        {
            enEscalera = true;
            rb.linearVelocity = Vector2.zero;
        }

        // ☠️ Zona de muerte
      if (other.CompareTag("ZonaMuerte"))
{
    sistemaVidas?.QuitarVida();

    // 💫 Reaparece en el punto de partida original
    transform.position = puntoDeInicio;
    rb.linearVelocity = Vector2.zero;

    Debug.Log("Kirsi ha reaparecido en su punto de partida.");
}


    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Escalera"))
        {
            enEscalera = false;
            animator.SetBool("Subiendo", false);
        }
    }

    // 🧍 Enemigos
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.collider.CompareTag("Enemigo"))
        {
            if (other.contacts[0].normal.y > 0.5f)
            {
                other.collider.GetComponent<EnemigoMariquita>()?.Morir();
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, salto * 0.8f);
            }
            else
            {
                sistemaVidas?.QuitarVida();
            }
        }
    }

    public void RecibirDanio(float cantidad)
    {
        animator.SetTrigger("Dañada");
        rb.AddForce(Vector2.up * 2f, ForceMode2D.Impulse);
        sistemaVidas?.QuitarVida();
    }
public void RalentizarTemporalmente(float duracion)
{
    // Si ya está ralentizada, reinicia el efecto
    StopAllCoroutines();
    StartCoroutine(Ralentizar(duracion));
}

private IEnumerator Ralentizar(float duracion)
{
    Debug.Log("💧 Kirsi ha sido alcanzada por una gota melancólica");
    
    float velocidadOriginal = velocidad;

    // Ralentiza
    velocidad = velocidadOriginal * 0.5f;  // Kirsi se mueve 50% más lento

    // Efecto visual opcional: puedes poner un color azulado
    SpriteRenderer sr = GetComponent<SpriteRenderer>();
    if (sr != null)
        sr.color = new Color(0.6f, 0.7f, 1f, 1f); // tono azulado temporal

    yield return new WaitForSeconds(duracion);

    // Vuelve a la velocidad normal
    velocidad = velocidadOriginal;

    // Restaura color normal
    if (sr != null)
        sr.color = Color.white;

    Debug.Log("Kirsi vuelve a su velocidad normal");
}


}
