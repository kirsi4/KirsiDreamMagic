using UnityEngine;
using UnityEngine.UI;

public class SistemaVidas : MonoBehaviour
{
    public int vidas = 3;
    public Image[] corazones;
    public Sprite Cristal_2;
    public Sprite Cristal_3;

    void Update()
    {
        // 🔁 Actualiza el estado visual de los corazones
        for (int i = 0; i < corazones.Length; i++)
        {
            if (i < vidas)
                corazones[i].sprite = Cristal_2;
            else
                corazones[i].sprite = Cristal_3;
        }
    }

public void QuitarVida()
{
    vidas--;

    if (vidas <= 0)
    {
        Debug.Log("Kirsi ha perdido todas las vidas 💔");

        // 💫 Intentar encontrar el panel aunque esté desactivado
        PantallaMuerte pantalla = FindAnyObjectByType<PantallaMuerte>(FindObjectsInactive.Include);

        if (pantalla != null)
        {
            pantalla.MostrarMuerte();
        }
        else
        {
            Debug.LogWarning("⚠️ No se encontró PantallaMuerte en la escena.");
        }

        ControlNiveles.instancia.QuitarVida();
    }
}



    public void SumarVida()
    {
        if (vidas < 3)
            vidas++;
    }
}
