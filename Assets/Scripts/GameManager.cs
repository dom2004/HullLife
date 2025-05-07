using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI playerScoreText;
    public TextMeshProUGUI enemyScoreText;
    public TextMeshProUGUI resultText;
    public Button restart; 

    private int playerScore = 0;
    private int enemyScore = 0;

    public BallController ball;

    public void PlayerScores()
    {
        Debug.Log("Player Scored!");
        playerScore++;
        playerScoreText.text = "Player: " + playerScore.ToString();
        ball.ResetBall();
        CheckGameOver();
    }

    public void EnemyScores()
    {
        Debug.Log("Enemy Scored!");
        enemyScore++;
        enemyScoreText.text = "Enemy: " + enemyScore.ToString();
        ball.ResetBall();
        CheckGameOver();
    }

    private void CheckGameOver()
    {
        if (playerScore >= 2)
        {
            EndGame("You Win!");
        }
        else if (enemyScore >= 2)
        {
            EndGame("You Lose!");
        }
    }

    private void EndGame(string message)
    {
        resultText.text = message;
        resultText.gameObject.SetActive(true);
        restart.gameObject.SetActive(true);

        if (message == "You Win!" && CoinManager.instance != null)
        {
            CoinManager.instance.AddCoins(5);
        }

        Time.timeScale = 0f;
    }

    public void StartGame()
    {
        playerScore = 0;
        enemyScore = 0;

        playerScoreText.text = "Player: 0";
        enemyScoreText.text = "Enemy: 0";

        resultText.gameObject.SetActive(false);
        restart.gameObject.SetActive(false);

        Time.timeScale = 1f;

        if (ball != null)
        {
            ball.ResetBall();
        }
    }
}
