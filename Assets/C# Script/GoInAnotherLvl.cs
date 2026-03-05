using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GoInAnotherLvl : MonoBehaviour
{
    public void ChangeScenes(string nextScenes)
    {
        SceneManager.LoadScene(nextScenes);
    }
}
