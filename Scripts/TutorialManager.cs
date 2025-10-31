using UnityEngine;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    public TMP_Text textoTutorial;
    private int etapa = 0;
    private bool primerCristal = false;
    private bool primerEnemigo = false;

    void Start()
    {
        MostrarTexto("Usa ← → o A/D para moverte por el jardín ");
    }

    void Update()
    {
        if (etapa == 0 && Input.GetAxis("Horizontal") != 0)
        {
            etapa = 1;
            MostrarTexto("Presiona ESPACIO para saltar sobre los pétalos ");
        }
        else if (etapa == 1 && Input.GetButtonDown("Jump"))
        {
            etapa = 2;
            MostrarTexto("Recolecta los cristales flotantes ");
        }
        else if (etapa == 2 && primerCristal)
        {
            etapa = 3;
            MostrarTexto("Cuidado con la Mariquita Sombría \nSi te toca pierdes vida, ¡pero puedes saltar sobre ella para vencerla!");
        }
        else if (etapa == 3 && primerEnemigo)
        {
            etapa = 4;
            MostrarTexto("¡Perfecto! Ahora reúne los 5 cristales antes de que el tiempo se agote ");
        }
    }

    void MostrarTexto(string texto)
    {
        textoTutorial.text = texto;
        CancelInvoke(nameof(LimpiarTexto));
        Invoke(nameof(LimpiarTexto), 5f);
    }

    void LimpiarTexto()
    {
        textoTutorial.text = "";
    }

    public void PrimerCristalRecolectado()
    {
        primerCristal = true;
    }

    public void PrimerEnemigoEliminado()
    {
        primerEnemigo = true;
    }
}
