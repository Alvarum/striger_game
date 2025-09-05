using UnityEngine;

public class GhostAI : MonoBehaviour
{
    // Velocidad del fantasma
    public float speed = 2f;

    // Referencia al transform del jugador (posición en el mundo)
    private Transform player;

    // Referencia al rigidbody del fantasma
    private Rigidbody2D rb;

    // Referencia al script del jugador (donde está la variable hasWeapon)
    private PlayerController playerController;

    void Start()
    {
        // Obtener el rigidbody del fantasma (para movimiento físico si lo usas)
        rb = GetComponent<Rigidbody2D>();

        // Buscar al objeto con tag "Player"
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            // Guardar su transform (posición)
            player = playerObj.transform;

            // Obtener también su script PlayerController
            playerController = playerObj.GetComponent<PlayerController>();
        }
    }

    void Update()
    {
        if (player != null)
        {
            // Calcular vector desde el fantasma hacia el jugador
            Vector3 direction = player.position - transform.position;

            // Como es 2D, aseguramos que Z no influya
            direction.z = 0;

            // Si el jugador tiene un arma → invertir dirección para que huya
            if (playerController != null && playerController.hasWeapon)
            {
                direction *= -1;
            }

            // Normalizamos para que la velocidad sea constante
            // y aplicamos movimiento frame a frame
            transform.position += direction.normalized * speed * Time.deltaTime;
        }
    }
}
