using UnityEngine;

public class MuroFantasma : MonoBehaviour
{
    public float tiempoVisible = 2f;
    public float tiempoInvisible = 2f;

    private SpriteRenderer spriteRenderer;
    private Collider2D colliderMuro;
    private float temporizador;
    private bool visible = true;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        colliderMuro = GetComponent<Collider2D>();
        temporizador = tiempoVisible;
    }

    void Update()
    {
        temporizador -= Time.deltaTime;

        if (temporizador <= 0)
        {
            visible = !visible;
            spriteRenderer.enabled = visible;
            colliderMuro.enabled = visible;
            temporizador = visible ? tiempoVisible : tiempoInvisible;
        }
    }
}
