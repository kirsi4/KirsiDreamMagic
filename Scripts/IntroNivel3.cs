using UnityEngine;
using TMPro;

public class IntroNivel3 : MonoBehaviour
{
    public GameObject panelIntro;
    public TMP_Text textoIntro;

    private string historia =
        "Palacio del Amor Corrupto – Nivel 3\n\n" +
        "El Palacio del Amor alguna vez fue un refugio de ternura.\n" +
        "La Reina del Amor ha sido corrompida por su propio reflejo, y su poder se ha vuelto destructivo.\n\n" +
        "Recolecta los cristales purificados, esquiva sus pétalos venenosos y Usa F para atacar.";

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
