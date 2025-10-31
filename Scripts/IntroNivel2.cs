using UnityEngine;
using TMPro;

public class IntroNivel2 : MonoBehaviour
{
    public GameObject panelIntro;
    public TMP_Text textoIntro;

    private string historia =
        " Bosque de los Recuerdos – Nivel 2 \n\n" +
        "Kirsi entra en un bosque donde las melodías del pasado resuenan entre los árboles.\n" +
        "Ecos de momentos felices y tristes la rodean,  las Libélulas intentan detener su avance.\n\n" +
        "Recolecta los Cristales del Amor ocultos entre las enredaderas y evita caer bajo el hechizo del bosque.";

    void Start()
    {
        textoIntro.text = historia;
        Time.timeScale = 0f; // pausa el juego al iniciar
    }

    public void EmpezarJuego()
    {
        panelIntro.SetActive(false);
        Time.timeScale = 1f; // reanuda el juego
    }
}
