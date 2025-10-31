using UnityEngine;
using TMPro;

public class IntroNivel6: MonoBehaviour
{
    [Header("UI de Introducción")]
    public GameObject panelIntro;       // Panel que cubre la pantalla
    public TMP_Text textoIntro;         // Texto donde aparecerá la narrativa
    public float velocidadEscritura = 0.03f; // velocidad para efecto "escritura"

   private string historia = 
    "Torre del Valor – Nivel 6\n\n" +
    "Kirsi asciende la antigua torre, donde el miedo intenta detenerla.\n" +
    "Cada piso pone a prueba su coraje, y solo enfrentando sus dudas podrá alcanzar la cima y liberar la luz del valor.";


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
