using UnityEngine;
using TMPro;

public class IntroNivel4 : MonoBehaviour
{
    public GameObject panelIntro;
    public TMP_Text textoIntro;

    private string historia =
        "Lago de la Melancolía – Nivel 4\n\n" +
        "Sobre Vive a la tristeza de Kirsi \n" +
        "Cuando ella siente que algo va salir mal.\n\n" +
        "Acompanala a salir de su tristeza.";

    void Start()
    {
        textoIntro.text = historia; // ← AQUÍ está la línea 18 (la que da error)
        Time.timeScale = 0f;
    }

    public void EmpezarJuego()
    {
        panelIntro.SetActive(false);
        Time.timeScale = 1f;
    }
}
