using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AllWins : MonoBehaviour
{
    public void ChangeScenes(string nextScenes)
    {
        if (EasyQuizWin.easyQuizWin && HardQuizWin.hardQuizWin)
        {
            SceneManager.LoadScene(nextScenes);
        }        
    }
}
