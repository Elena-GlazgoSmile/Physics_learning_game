using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EasyQuizWin : MonoBehaviour
{
    public static bool easyQuizWin = false;
    public Button button;
    public void Win()
    {
        if(button.onClick != null)
        {
            easyQuizWin = true;
        }
    }
}
