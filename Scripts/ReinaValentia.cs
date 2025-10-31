using UnityEngine;

public class ReinaValentia : MonoBehaviour
{
    public float velocidad = 2f;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // Aquí iría el movimiento o lógica de ataque de la Reina
    }

    void LateUpdate()
    {
        // 🔒 Evita que las animaciones cambien su tamaño
        transform.localScale = new Vector3(1f, 1f, 1f);
    }
}
