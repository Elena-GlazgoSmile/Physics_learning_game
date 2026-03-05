using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public static bool thirdWin;
    public string numberScene;
    public int score = 0;
    public Text scoreDisplay;

    private void Update()
    {
        scoreDisplay.text = "Ñ÷¸ò: " + score.ToString();
        if (score >= 8)
        {
            thirdWin = true;
            SceneManager.LoadScene(numberScene);
        }
    }
    public void Kill()
    {
        score++;
    }
}
