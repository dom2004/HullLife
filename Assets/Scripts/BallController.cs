using System.Collections;
using UnityEngine;

public class BallController : MonoBehaviour
{
    public float speed = 5f;
    private Vector2 direction;

    void Start()
    {
        // Start with a random direction
        direction = new Vector2(Random.Range(0.8f, 1f), Random.Range(-1f, 1f)).normalized;
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);
    }

    // Handle collision with paddles and walls
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Paddle"))
        {
            direction.x = -direction.x;  
        }
        else if (collision.gameObject.CompareTag("Wall"))
        {
            direction.y = -direction.y;  
        }
    }

    public void ResetBall()
    {
        StartCoroutine(ResetAfterDelay());
    }

    private IEnumerator ResetAfterDelay()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;

        yield return new WaitForSeconds(3f);

        transform.position = Vector2.zero;
    }
}
