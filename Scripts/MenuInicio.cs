using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuInicio : MonoBehaviour
{
    public void Jugar()
    {
        // Cargar el primer nivel
        SceneManager.LoadScene("Nivel1");
    }

    public void Salir()
    {
        // Cerrar el juego (solo funciona en build)
        Application.Quit();
        Debug.Log("Saliendo del juego...");
    }
}
