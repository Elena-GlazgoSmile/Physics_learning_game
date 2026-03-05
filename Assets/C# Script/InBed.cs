using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InBed : MonoBehaviour
{
    public string nextScene;

    public void OnTriggerEnter2D(Collider2D other)
    {
        SceneManager.LoadScene(nextScene);      
    }   
}
