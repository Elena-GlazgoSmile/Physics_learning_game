using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HardQuizWin : MonoBehaviour
{
    public static bool hardQuizWin = false;
    public Button button;
    public void Win()
    {
        if (button.onClick != null)
        {
            hardQuizWin = true;
        }
    }
}
