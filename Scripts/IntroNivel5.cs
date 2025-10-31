using UnityEngine;
using TMPro;

public class IntroNivel5 : MonoBehaviour
{
    [Header("UI de Introducción")]
    public GameObject panelIntro;       // Panel que cubre la pantalla
    public TMP_Text textoIntro;         // Texto donde aparecerá la narrativa
    public float velocidadEscritura = 0.03f; // velocidad para efecto "escritura"

   private string historia = 
    "Kirsi desciende a una cueva donde los ecos cobran vida. " +
    "Cada paso devuelve su voz convertida en susurros que la confunden y la retan a seguir adelante entre la oscuridad.";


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
