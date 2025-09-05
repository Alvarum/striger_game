using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{

    public float speed = 5f;
    private Rigidbody2D rb;


    // vida del player
    public int maxHealth = 5;
    private int currentHealth;

    // maximos respawns
    public int maxRespawns = 3;
    private int remainingRespawns;


    // cosas de la ui
    public Text healtText;
    public GameObject gameOverPanel;


    // estado del player
    public bool hasWeapon = false;
    private Vector2 lastMoveDir = Vector2.right;
    private Vector3 respawnPoint;


    void Start()
    {
        // obtener el rigidbody
        rb = GetComponent<Rigidbody2D>();

        // le asigna la gravedad
        rb.gravityScale = 0;

        // inicializar la vida
        currentHealth = maxHealth;

        // el respawn point seria la posicion donde inicia el jugador
        respawnPoint = transform.position;

        // actualiza la ui
        UpdateHealthUI();

        // inicializar respawns
        remainingRespawns = maxRespawns;


        // ocultar el panel
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

    }

    void Update()
    {
        // Leer input de teclado (WASD o flechas)
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");

        // Vector de movimiento
        Vector2 movement = new Vector2(moveX, moveY);
        if (movement.sqrMagnitude > 0.01f)
        {
            // Normalizar diagonales pa que no ande mas rápido
            movement = movement.normalized;
            // Guardar última dirección
            lastMoveDir = movement;
        }

        // Mover jugador aplicando velocidad
        rb.linearVelocity = movement * speed;
    }


    void OnCollisionEnter2D(Collision2D collision)
    // Actualiza cositas cuando colisiona con alguna cosilla
    {
        if (collision.collider.CompareTag("Enemy"))
        {

            // si ya tiene arma, ataca
            if (hasWeapon)
            {
                // Destruye al supuesto fantasma jej
                Destroy(collision.gameObject);
                // se le queda el arma clavada al fantasma
                hasWeapon = false;
                Debug.Log("Te pitiaste un fantasma");
            }
            else
            {
                TakeDamage(1);
            }

        }
        else if (collision.collider.CompareTag("Weapon"))
        {
            if (!hasWeapon)
            {
                // recoge el cuchillo
                hasWeapon = true;
                // lo saca del mapa
                Destroy(collision.gameObject);
                Debug.Log("Arma recogida");
                
            }

        }
//        else if (collision.collider.CompareTag("Checkpoint"))
//        {
//            respawnPoint = other.transform.position;
//            Destroy(other.gameObject);
//        }
    }

    void TakeDamage(int amount)
    // Metodo para tomar daño
    {
        // le resta la cantidad de vida que se le pasa como argumento
        currentHealth -= amount;

        // imprime la vida actual en consola
        Debug.Log("Health: " + currentHealth);


        // loacaliza en la UI
        UpdateHealthUI();
        // se suicida si se queda sin vida
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    // Metodo para morir
    {

        // le quita una vida
        remainingRespawns--;
        Debug.Log("Respawns: " + remainingRespawns);

        // si quedan respawns
        if (remainingRespawns > 0)
        {
            // Me imagino que aquí debo poner el trigger para la animación
            // de muerte dsps

            // Si el panel de game over no es null lo activa
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }

            // si el jugador se queda sin vida se le resta un respawn
            Invoke(nameof(Respawn), 1f);
        }
        // si los respawns se acabaron
        else
        {
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }

            Debug.Log("Te pitiaste");
            enabled = false;
        }

    }

    void Respawn()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
        currentHealth = maxHealth;
        UpdateHealthUI();
        transform.position = respawnPoint;
        rb.linearVelocity = Vector2.zero;
    }

    void UpdateHealthUI()
    {
//        if (healthText != null)
//            healthText.text = "Salud: " + currentHealth;
    }

    void ShootWeapon()
    {
        if (bulletPrefab != null)
        {
            GameObject bala = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
//            Bullet bulletScript = bala.GetComponent<Bullet>();
//            bulletScript.SetDirection(lastMoveDir);
        }
    }

    public GameObject bulletPrefab;
}
