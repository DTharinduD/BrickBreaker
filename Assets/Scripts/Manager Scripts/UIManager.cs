using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{

    public int _score;
    public Text _scoreText;

    public Text _gameOverTextUI;

    private void Start()
    {
        
    }

    private void Update()
    {
        if (_score == 10)
        {
            _gameOverTextUI.text = "You Win!";
            _gameOverTextUI.gameObject.SetActive(true);
            Time.timeScale = 0f;
        }   
    }


    public void UpdateScore()
    {
        _score++;
        _scoreText.text = "Score: " + _score.ToString();
    }

    public void GameOver()
    {
        _gameOverTextUI.gameObject.SetActive(true);
        Time.timeScale = 0f;
    }
}//class
