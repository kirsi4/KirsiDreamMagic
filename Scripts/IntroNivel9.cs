using UnityEngine;
using TMPro;

public class IntroNivel9: MonoBehaviour
{
    [Header("UI de Introducción")]
    public GameObject panelIntro;       // Panel que cubre la pantalla
    public TMP_Text textoIntro;         // Texto donde aparecerá la narrativa
    public float velocidadEscritura = 0.03f; // velocidad para efecto "escritura"

 private string historia = 
    "Trono del Terror – Nivel 9\n\n" +
    "Kirsi entra en el dominio de la Reina del Miedo, donde las sombras cobran forma y los susurros se vuelven gritos.\n" +
    "Cada paso es una prueba de valentía: solo enfrentando su propio temor podrá romper el hechizo que domina este oscuro trono.";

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
