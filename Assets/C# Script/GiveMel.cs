using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GiveMel : MonoBehaviour
{
    public static int number;
    public int[] items;
    public GameObject mel;


    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player" && number == 0)
        {
            number++;
            mel.SetActive(true);
        }
    }
}
