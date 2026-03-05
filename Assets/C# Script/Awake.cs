using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Awake : MonoBehaviour
{
    public GameObject player;
    public GameObject bed;
    public GameObject sleep;

    public void Wake()
    {        
        player.SetActive(true);
        bed.SetActive(true);
        sleep.SetActive(false);
        
    }
   
}
