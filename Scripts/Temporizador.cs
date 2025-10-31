using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Temporizador : MonoBehaviour
{
    [Header("Configuración de Tiempo")]
    public TMP_Text textoTiempo;
    public int tiempoInicial = 120;  // segundos iniciales
    private float tiempoRestante;

    void Start()
    {
        tiempoRestante = tiempoInicial;
    }

    void Update()
    {
        if (tiempoRestante > 0)
        {
            tiempoRestante -= Time.deltaTime;

            int minutos = Mathf.FloorToInt(tiempoRestante / 60);
            int segundos = Mathf.FloorToInt(tiempoRestante % 60);

            if (textoTiempo != null)
                textoTiempo.text = $"Tiempo: {minutos:00}:{segundos:00}";
        }
        else
        {
            // 🔔 Se acabó el tiempo
            tiempoRestante = 0;
            PerderPorTiempo();
        }
    }

    // ✅ Llamado cuando se completa un nivel
    public void GanarNivel()
    {
        Debug.Log("🌸 Nivel completado. Avanzando...");
        string nivelActual = SceneManager.GetActiveScene().name;
        ControlNiveles.instancia.CompletarNivel(nivelActual);
    }

    // 💔 Llamado cuando el tiempo llega a cero
    void PerderPorTiempo()
    {
        Debug.Log("⏳ Tiempo agotado. El jardín se marchita...");

        // Mostrar pantalla de derrota
        PantallaMuerte pantalla = FindAnyObjectByType<PantallaMuerte>(FindObjectsInactive.Include);

        if (pantalla != null)
        {
            pantalla.MostrarMuerte();
        }
        else
        {
            Debug.LogWarning("⚠️ No se encontró PantallaMuerte en la escena.");
        }

        // Notificar al sistema global de niveles
        if (ControlNiveles.instancia != null)
        {
            ControlNiveles.instancia.QuitarVida();
        }
    }

    // ⏰ Resta segundos (por enemigos o penalizaciones)
    public void RestarTiempo(int segundos)
    {
        tiempoRestante -= segundos;
        if (tiempoRestante < 0)
            tiempoRestante = 0;
    }
}
