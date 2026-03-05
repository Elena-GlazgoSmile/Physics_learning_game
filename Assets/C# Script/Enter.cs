using UnityEngine;
using UnityEngine.SceneManagement;

public class Enter : MonoBehaviour
{
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            if (QuestCloud.firstWin && Logika.SecondWin || ScoreManager.thirdWin)
                ChangeScene("HappyEnd");
            else
            {
                ChangeScene("BadEnd");
            }
        }
    }
    public void ChangeScene(string scene)
    {
        SceneManager.LoadScene(scene);
    }
}
