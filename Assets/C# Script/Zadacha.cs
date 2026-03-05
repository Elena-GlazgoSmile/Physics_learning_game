using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Zadacha : MonoBehaviour
{
    public string numberScenes;
    public GameObject desk;
    public static int a = 0;

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player" && GiveMel.number > 0 && a <= 0)
        {
            ++a;
            SceneManager.LoadScene(numberScenes);
        }
    }
}
