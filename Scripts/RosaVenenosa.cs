using UnityEngine;

public class RosaVenenosa : MonoBehaviour
{
    public GameObject proyectilPrefab; // 💚 Prefab del proyectil
    public Transform puntoDisparo;     // 🌿 Punto desde donde sale el proyectil
    public float intervaloDisparo = 2f;

    private float temporizador;

    void Update()
    {
        temporizador += Time.deltaTime;

        if (temporizador >= intervaloDisparo)
        {
            Disparar();
            temporizador = 0f;
        }
    }

  void Disparar()
{
    if (proyectilPrefab != null && puntoDisparo != null)
    {
        // 🧠 Crea el proyectil exactamente en el punto de disparo (coordenadas locales de la Rosa)
        GameObject nuevoProyectil = Instantiate(proyectilPrefab, puntoDisparo.position, Quaternion.identity);

        // 🎯 Calcula dirección según hacia dónde mira la rosa
        float direccion = transform.localScale.x > 0 ? -1f : 1f; // cambia signo si dispara al lado opuesto

        // 💨 Lanza el proyectil
        ProyectilToxico p = nuevoProyectil.GetComponent<ProyectilToxico>();
        p.Disparar(new Vector2(direccion, 0f));
    }
}


}
