using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class QuestCloud : MonoBehaviour
{
    public static bool firstWin = false;
    public static int questNumber;
    public int[] items;
    public GameObject[] clouds;
    public GameObject barrier;
    public GameObject paper;


    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag!= "Player" && other.gameObject.GetComponent<PickUp>().id == items[questNumber])
        {
            questNumber++;
            Destroy(other.gameObject);
            CheckQuest();
        }
    }
    public void CheckQuest()
    {
        if (questNumber == 1)
        {
            barrier.SetActive(false);
            paper.SetActive(true);
            firstWin = true;
        }
        if (questNumber == 2)
        {
        
        }
    }
}
