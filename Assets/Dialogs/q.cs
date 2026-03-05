using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class q : MonoBehaviour
{
    public string nextScene;
    public Animator startAnim;
    public NewBehaviourScript dm;


    public void OnTriggerEnter2D(Collider2D other)
    {
        startAnim.SetBool("startOpen", true);

    }
    public void OnTriggerExit2D(Collider2D other)
    {
        startAnim.SetBool("startOpen", false);
        dm.EndDialog();
    }
}