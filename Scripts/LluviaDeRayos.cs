using UnityEngine;

public class LluviaDeRayos : MonoBehaviour
{
    public GameObject prefabRayo;      // asigna tu prefab de rayo
    public float intervalo = 3f;       // cada cuánto cae un rayo
    public float minX = -8f;           // límites del escenario
    public float maxX = 8f;
    public float alturaSpawn = 6f;     // desde dónde cae
    public AudioClip sonidoRayo;       // opcional
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        InvokeRepeating(nameof(GenerarRayo), 1f, intervalo);
    }

    void GenerarRayo()
    {
        float x = Random.Range(minX, maxX);
        Vector3 posicion = new Vector3(x, alturaSpawn, 0);
        Instantiate(prefabRayo, posicion, Quaternion.identity);

        if (sonidoRayo && audioSource)
            audioSource.PlayOneShot(sonidoRayo);
    }
}
