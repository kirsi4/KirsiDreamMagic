using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class PantallaMuerte : MonoBehaviour
{
    public GameObject panelMuerte;
    public TMP_Text textoMuerte;

    void Start()
    {
        if (panelMuerte != null)
            panelMuerte.SetActive(false);
    }

    public void MostrarMuerte()
    {
        StartCoroutine(MostrarYReiniciar());
    }

  IEnumerator MostrarYReiniciar()
{
    // 💔 Mostrar el panel
    if (panelMuerte != null)
    {
        panelMuerte.SetActive(true);
        textoMuerte.text = "💔 Kirsi ha muerto...  💔";
    }

    // 🕒 Pausa el juego y espera usando tiempo real
    Time.timeScale = 0f;
    float duracionPantalla = 6f; // ⏳ aquí ajustas la duración visible del panel

    float contador = 0f;
    while (contador < duracionPantalla)
    {
        contador += Time.unscaledDeltaTime; // tiempo real aunque el juego esté pausado
        yield return null;
    }

    // 🔁 Reanuda el juego y reinicia desde checkpoint o nivel 1
    Time.timeScale = 1f;
    ControlNiveles.instancia.ReiniciarDesdeCheckpoint();
}

}
