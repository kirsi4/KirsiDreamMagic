using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class ControlFragmento : MonoBehaviour
{
    public int totalCristales = 5;
    private int cristalesRecolectados = 0;
    public TMP_Text textoCristales;

    void Start()
    {
        ActualizarTexto();
    }

    public void SumarCristal()
    {
        cristalesRecolectados++;
        ActualizarTexto();

        if (cristalesRecolectados >= totalCristales)
        {
            NivelCompletado();
        }
    }

    void ActualizarTexto()
    {
        if (textoCristales != null)
            textoCristales.text = $"Cristales: {cristalesRecolectados}/{totalCristales}";
    }

    void NivelCompletado()
    {
        Debug.Log("✨ Nivel completado por cristales");
        string nivelActual = SceneManager.GetActiveScene().name;
        ControlNiveles.instancia.CompletarNivel(nivelActual);
        Debug.Log($"🔹 Se llama a CompletarNivel desde: {nivelActual}");

    }

public bool HaRecolectadoTodos()
{
    Debug.Log($"🔍 Fragmentos recolectados: {cristalesRecolectados}/{totalCristales}");
    return cristalesRecolectados >= totalCristales;
}


}
