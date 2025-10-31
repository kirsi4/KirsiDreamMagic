using UnityEngine;
using UnityEngine.SceneManagement;

public class ControlNiveles : MonoBehaviour
{
    public static ControlNiveles instancia;

    [Header("Sistema General")]
    public int vidas = 3;
    public int ultimoCheckpoint = 1; // por defecto empieza en Nivel1

    void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject);

            // 🔁 Recuperar checkpoint guardado (si existe)
            ultimoCheckpoint = PlayerPrefs.GetInt("ultimoCheckpoint", 1);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // 🔻 Restar vida globalmente
    public void QuitarVida()
    {
        vidas--;

        if (vidas <= 0)
        {
            vidas = 3;
            Debug.Log("💔 Kirsi ha muerto. Regresando al checkpoint...");
            ReiniciarDesdeCheckpoint();
        }
    }

    // 🌸 Cambiar de nivel
    public void CompletarNivel(string nombreNivel)
    {
        switch (nombreNivel)
        {
            case "Nivel1":
                CargarNivel("Nivel2");
                break;

            case "Nivel2":
                CargarNivel("Nivel3"); // Boss 1
                break;

            case "Nivel3":
                ultimoCheckpoint = 3;
                PlayerPrefs.SetInt("ultimoCheckpoint", ultimoCheckpoint);
                PlayerPrefs.Save();
                CargarNivel("Nivel4");
                break;

            case "Nivel4":
                CargarNivel("Nivel5");
                break;

            case "Nivel5":
                CargarNivel("Nivel6"); // Boss 2
                break;

            case "Nivel6":
                ultimoCheckpoint = 6;
                PlayerPrefs.SetInt("ultimoCheckpoint", ultimoCheckpoint);
                PlayerPrefs.Save();
                CargarNivel("Nivel7");
                break;

            case "Nivel7":
                CargarNivel("Nivel8");
                break;

            case "Nivel8":
                CargarNivel("Nivel9");
                break;

            case "Nivel9":
                CargarNivel("Nivel10"); // Boss final
                break;

            case "Nivel10":
                Debug.Log("🏆 ¡Juego completado!");
                SceneManager.LoadScene("PantallaFinal");
                break;
        }


    }

    // 🌀 Cargar nivel
    public void CargarNivel(string nombre)
    {
        SceneManager.LoadScene(nombre);
    }

    // 💾 Reiniciar desde último checkpoint persistente
    public void ReiniciarDesdeCheckpoint()
    {
        ultimoCheckpoint = PlayerPrefs.GetInt("ultimoCheckpoint", 1);

        if (ultimoCheckpoint == 6)
            SceneManager.LoadScene("Nivel6");
        else if (ultimoCheckpoint == 3)
            SceneManager.LoadScene("Nivel3");
        else
            SceneManager.LoadScene("Nivel1");

        vidas = 3;
    }
}
