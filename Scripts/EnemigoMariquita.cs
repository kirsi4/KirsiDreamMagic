using UnityEngine;

public class EnemigoMariquita : MonoBehaviour
{
    public float velocidad = 2f;
    private Rigidbody2D rb;
    private bool moviendoDerecha = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (moviendoDerecha)
            rb.linearVelocity = new Vector2(velocidad, rb.linearVelocity.y);
        else
            rb.linearVelocity = new Vector2(-velocidad, rb.linearVelocity.y);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Borde"))
        {
            moviendoDerecha = !moviendoDerecha;
            transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
        }
    }

    public void Morir()
    {
        Destroy(gameObject);
    }
}
