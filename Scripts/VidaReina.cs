using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class VidaReina : MonoBehaviour
{
    [Header("Configuración de Vida")]
    public int vidasTotales = 3;
    private int vidasActuales;

    [Header("Referencias UI")]
    public GameObject barraVidaReina; // Panel que contiene los corazones
    public Image[] corazones;          // Imágenes Vida1, Vida2, Vida3

    private Animator anim;
    private bool reinaDerrotada = false; // ⚔️ Marca que la Reina fue vencida

    void Start()
    {
        vidasActuales = vidasTotales;
        anim = GetComponent<Animator>();
        ActualizarBarra();
    }

    public void RecibirDanio(int cantidad)
    {
        if (reinaDerrotada) return; // No recibe más daño tras morir

        vidasActuales -= cantidad;
        if (vidasActuales < 0)
            vidasActuales = 0;

        ActualizarBarra();

        if (vidasActuales <= 0)
        {
            Morir();
        }
        else if (anim != null)
        {
            anim.SetTrigger("Dañada");
        }
    }

    void ActualizarBarra()
    {
        for (int i = 0; i < corazones.Length; i++)
            corazones[i].enabled = i < vidasActuales;
    }

    // 🕯️ Muerte de la Reina del Amor
    void Morir()
    {
        reinaDerrotada = true;

        if (anim != null)
            anim.SetTrigger("Morir");

        Debug.Log("💔 La Reina del Amor ha sido derrotada.");

        if (barraVidaReina != null)
            barraVidaReina.SetActive(false);

        // 💾 Guardar checkpoint (nivel 3)
        if (ControlNiveles.instancia != null)
        {
            ControlNiveles.instancia.ultimoCheckpoint = 3;
            PlayerPrefs.SetInt("ultimoCheckpoint", 3);
            PlayerPrefs.Save();
        }

        // 🌸 Inicia la corrutina de muerte visual y verificación
        StartCoroutine(ProcesoDeMuerte());
    }

    IEnumerator ProcesoDeMuerte()
    {
        // 🕯️ Esperar animación de muerte
        yield return new WaitForSeconds(2f);

        // 🌫️ Desaparecer físicamente del juego
        Destroy(gameObject);

        // 💎 Esperar a que el jugador recoja todos los fragmentos
        ControlFragmento controlFragmento = FindObjectOfType<ControlFragmento>();
        if (controlFragmento != null)
        {
            Debug.Log("⏳ Esperando a que se recojan todos los fragmentos...");
            yield return new WaitUntil(() => controlFragmento.HaRecolectadoTodos());
        }
        else
        {
            Debug.LogWarning("⚠️ No se encontró ControlFragmento en la escena.");
        }

        // ✅ Avanzar al siguiente nivel
        Debug.Log("✨ Reina derrotada y fragmentos completos — Avanzando al Nivel 4...");
        yield return new WaitForSeconds(1.5f);
        ControlNiveles.instancia.CompletarNivel("Nivel3");
    }
}
