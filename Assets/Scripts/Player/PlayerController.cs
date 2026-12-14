using UnityEngine;
using UnityEngine.SceneManagement;


public class PlayerController : MonoBehaviour
{

    private void OnCollisionStay2D(Collision2D other)
    {
        if (other.transform.CompareTag("Enemy"))
        {
            TakeDamage();
        }
    }
    private void TakeDamage()
    {
        if (Time.time > _damageCoolDownTimer)
        {
            playerHealth--;
            _damageCoolDownTimer = Time.time + damageCooldown;
        }

        if (playerHealth <= 0)
        {
            RestartScene();
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(groundCheck.position, groundBoxSize);

    }
    private static void RestartScene()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public int playerHealth = 3;
    public float damageCooldown;
    private float _damageCoolDownTimer;
    public float moveSpeed = 5f;
    public float jumpSpeed = 7f;
    public bool playerIsGrounded;
    public Transform groundCheck;
    public LayerMask whatIsGround;
    public Vector2 groundBoxSize = new Vector2(0.8f, 0.2f);
    private InputManager _input;
    private Rigidbody2D _rigidbody2D;
    
    

    public float killCircleSize = 0.2f;

    private void Update()
    {
        playerIsGrounded = Physics2D.OverlapBox(groundCheck.position, groundBoxSize, 0f, whatIsGround);

        if (_input.Jump && playerIsGrounded)
        {
            _rigidbody2D.linearVelocityY = jumpSpeed;
        }
        Attack();
    }
        private void FixedUpdate()
    {
        _rigidbody2D.linearVelocityX = _input.Horizontal * moveSpeed;
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.transform.CompareTag("Death"))
        {
            RestartScene();
        }
    }
    private void Start()
    {
        _input = GetComponent<InputManager>();
        _rigidbody2D = GetComponent<Rigidbody2D>();
    }
    private void Attack()
    {
        if (!Physics2D.OverlapCircle(groundCheck.position, killCircleSize, LayerMask.GetMask("Enemy"))) return;

        var enemyColliders = Physics2D.OverlapCircleAll(groundCheck.position, killCircleSize, LayerMask.GetMask("Enemy"));

        foreach (var enemy in enemyColliders)
        {
            Destroy(enemy.gameObject);
            _rigidbody2D.linearVelocityY = jumpSpeed / 1.3f;

        }
    }
}