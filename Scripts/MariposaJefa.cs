using UnityEngine;
using System.Collections;

public class MariposaJefa : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 2f;
    public Transform puntoIzquierda;
    public Transform puntoDerecha;
    private bool moviendoDerecha = true;

    [Header("Ataque")]
    public GameObject corazonPrefab;
    public Transform puntoDisparo;
    public float intervaloDisparo = 2.5f;
    private bool puedeDisparar = true;

    void Update()
    {
        Mover();
        if (puedeDisparar)
            StartCoroutine(Disparar());
    }

    void Mover()
    {
        if (moviendoDerecha)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                new Vector2(puntoDerecha.position.x, transform.position.y),
                velocidad * Time.deltaTime
            );

            // Cuando llega al límite derecho, cambia dirección
            if (Vector2.Distance(transform.position, puntoDerecha.position) < 0.1f)
                moviendoDerecha = false;

            transform.localScale = new Vector3(1, 1, 1); // mirar a la derecha
        }
        else
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                new Vector2(puntoIzquierda.position.x, transform.position.y),
                velocidad * Time.deltaTime
            );

            // Cuando llega al límite izquierdo, cambia dirección
            if (Vector2.Distance(transform.position, puntoIzquierda.position) < 0.1f)
                moviendoDerecha = true;

            transform.localScale = new Vector3(-1, 1, 1); // mirar a la izquierda
        }
    }

    IEnumerator Disparar()
    {
        puedeDisparar = false;
        yield return new WaitForSeconds(intervaloDisparo);

        if (corazonPrefab && puntoDisparo)
            Instantiate(corazonPrefab, puntoDisparo.position, Quaternion.identity);

        puedeDisparar = true;
    }
}
