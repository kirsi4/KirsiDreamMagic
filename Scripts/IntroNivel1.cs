using UnityEngine;
using TMPro;

public class IntroNivel1 : MonoBehaviour
{
    public GameObject panelIntro;
    public TMP_Text textoIntro;
    public Temporizador temporizador; // 👈 arrástralo en el Inspector

    private string historia =
        " Jardín de los Sueños – Nivel 1 \n\n" +
        "Kirsi despierta en el Jardín de los Sueños, un lugar donde las flores cantan y los cristales flotan.\n" +
        "Pero no todo es calma... las Mariquitas Sombrías han invadido el jardín.\n\n" +
        "Recolecta los 5 Cristales del Amor para restaurar la armonía y abrir el portal al siguiente reino.";

    void Start()
    {
        textoIntro.text = historia;

        // Desactivar el temporizador hasta que empiece el juego
        if (temporizador != null)
            temporizador.enabled = false;

        Time.timeScale = 0f; // ⏸️ pausa el juego
    }

    public void EmpezarJuego()
    {
        panelIntro.SetActive(false);
        Time.timeScale = 1f; // ▶️ reanuda el tiempo

        if (temporizador != null)
            temporizador.enabled = true; // ✅ ahora sí empieza el tiempo

        // Debug.Log("🌷 Comienza la aventura de Kirsi en el Jardín de los Sueños");
    }
}
