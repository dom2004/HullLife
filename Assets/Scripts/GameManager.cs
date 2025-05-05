using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI playerScoreText;
    public TextMeshProUGUI enemyScoreText;

    private int playerScore = 0;
    private int enemyScore = 0;

    public BallController ball;

    public void PlayerScores()
    {
        Debug.Log("Player Scored!");
        playerScore++;
        playerScoreText.text = "Player: " + playerScore.ToString();
        ball.ResetBall();
    }

    public void EnemyScores()
    {
        Debug.Log("Enemy Scored!");
        enemyScore++;
        enemyScoreText.text = "Enemy: " + enemyScore.ToString();
        ball.ResetBall();
    }
}
