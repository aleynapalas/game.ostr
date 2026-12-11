using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public AudioClip coinSound;
    public AudioClip hurtSound;
    public AudioClip winSound;
    private Rigidbody2D rb;
    private bool isGrounded;
    private bool isDead = false;

    void Die()
    {
    if (isDead) return;
    isDead = true;
    AudioSource.PlayClipAtPoint(hurtSound, transform.position);
    Invoke("RestartLevel", 0.6f);
    }

    void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);

        if ((Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }

        if (transform.position.y < -10f)
        {
            Die();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("Coin"))
    {
        FindObjectOfType<GameManager>().AddScore(1);
        AudioSource.PlayClipAtPoint(coinSound, transform.position);
        Destroy(other.gameObject);
    }

    if (other.CompareTag("Hazard"))
    {
        Die();
        
    }

    if (other.CompareTag("Finish"))
    {
            AudioSource.PlayClipAtPoint(winSound, transform.position);
        FindObjectOfType<GameManager>().FinishLevel();
    }
}


}