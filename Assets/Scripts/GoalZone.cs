using UnityEngine;

public class GoalZone : MonoBehaviour
{
    public bool isPlayerGoal = true;
    public GameManager gameManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ball"))
        {
            Debug.Log("Goal triggered: " + (isPlayerGoal ? "Player" : "Enemy"));

            if (isPlayerGoal)
                gameManager.PlayerScores();
            else
                gameManager.EnemyScores();
        }
    }
}
