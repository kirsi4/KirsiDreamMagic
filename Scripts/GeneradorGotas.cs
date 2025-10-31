using UnityEngine;

public class GeneradorGotas : MonoBehaviour
{
    public GameObject gotaPrefab;
    public float ancho = 30f;
    public float intervalo = 0.5f;

    void Start()
    {
        InvokeRepeating(nameof(GenerarGota), 0f, intervalo);
    }

    void GenerarGota()
    {
        float x = transform.position.x + Random.Range(-ancho / 2f, ancho / 2f);
        Vector3 pos = new Vector3(x, transform.position.y, 0f);
        Instantiate(gotaPrefab, pos, Quaternion.identity);
    }
}
