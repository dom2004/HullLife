using UnityEngine;

public class EnemyPaddleAI : MonoBehaviour
{
    public Transform ball;         // Assign the Ball GameObject here
    public float speed = 4f;       // Movement speed
    public float followDelay = 0.1f; // Makes AI feel more natural (optional)

    private void Update()
    {
        if (ball == null) return;

        // Follow ball only on the Y axis
        Vector3 targetPosition = new Vector3(transform.position.x, ball.position.y, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, targetPosition, followDelay * speed * Time.deltaTime);
    }
}
