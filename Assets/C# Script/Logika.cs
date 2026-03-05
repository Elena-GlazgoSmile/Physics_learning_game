using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Logika : MonoBehaviour
{
    public string newQuestion;
    public string nextScene;
    public Text QuestionText;
    public Button Button1;
    public Button Button2;
    public Button Button3;
    public Button Button4;
    public static bool SecondWin = false;
    // Start is called before the first frame update
    void Start()
    {

    }
    public void AnswerTrue()
    {
        SecondWin = true;
        SceneManager.LoadScene(nextScene);
    }
    public void AnswerFalse()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
