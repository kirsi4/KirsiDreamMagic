using UnityEngine;
using TMPro;

public class IntroNivel8: MonoBehaviour
{
    [Header("UI de Introducción")]
    public GameObject panelIntro;       // Panel que cubre la pantalla
    public TMP_Text textoIntro;         // Texto donde aparecerá la narrativa
    public float velocidadEscritura = 0.03f; // velocidad para efecto "escritura"

 private string historia = 
    "Cielo de las Libélulas – Nivel 8\n\n" +
    "Kirsi asciende a los cielos donde las libélulas custodian la luz del amanecer.\n" +
    "Cada destello que sigue la eleva más alto, pero un solo error puede hacerla caer entre las nubes del olvido.";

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
