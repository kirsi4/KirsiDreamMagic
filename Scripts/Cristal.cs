using UnityEngine;

public class Cristal : MonoBehaviour
{
    private bool recogido = false; // evita sumar doble

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (recogido) return;

        if (collision.CompareTag("Player"))
        {
            var control = FindObjectOfType<ControlFragmento>();
            if (control != null)
            {
                control.SumarCristal();
                Debug.Log("💎 Cristal recogido correctamente");
            }
            else
            {
                Debug.LogWarning("⚠️ No se encontró ControlFragmento en la escena.");
            }

            recogido = true;
            Destroy(gameObject); // elimina el cristal del mapa
        }
    }
}
