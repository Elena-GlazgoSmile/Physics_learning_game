using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PaperActive : MonoBehaviour
{
    public GameObject chair;
    public string nextScene;
    public static int a = 0;
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player" && QuestCloud.firstWin && a <= 0)
        {
            ++a;
            SceneManager.LoadScene(nextScene);
            
        }
    }
}
