using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI playerScores;
    public TextMeshProUGUI computerScores;
    public Ball ball;
    private int _playerCount;
    private int _computerCount;

    public void PlayerScores()
    {
        _playerCount++;

        this.ball.ResetPosition();
        playerScores.text = _playerCount.ToString();
    }

    public void ComputerScores()
    {
        _computerCount++;

        this.ball.ResetPosition();
        computerScores.text = _computerCount.ToString();
    }
}
