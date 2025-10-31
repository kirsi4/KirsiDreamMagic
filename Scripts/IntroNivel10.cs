using UnityEngine;
using TMPro;

public class IntroNivel10 : MonoBehaviour
{
    [Header("UI de Introducción")]
    public GameObject panelIntro;       // Panel que cubre la pantalla
    public TMP_Text textoIntro;         // Texto donde aparecerá la narrativa
    public float velocidadEscritura = 0.03f; // velocidad para efecto "escritura"

    private string historia = 
        "Despertar – Nivel 10\n\n" +
        " Kirsi Despertara de  sueno .\n" +
        " Derrota a tu sombra… y despierta.";

    void Start()
    {
        Time.timeScale = 0f; // pausa el juego
        panelIntro.SetActive(true);
        StartCoroutine(MostrarTextoGradualmente());
    }

    System.Collections.IEnumerator MostrarTextoGradualmente()
    {
        textoIntro.text = "";
        foreach (char letra in historia)
        {
            textoIntro.text += letra;
            yield return new WaitForSecondsRealtime(velocidadEscritura);
        }
    }

    public void EmpezarJuego()
    {
        panelIntro.SetActive(false);
        Time.timeScale = 1f; // reanuda el juego
    }
}
