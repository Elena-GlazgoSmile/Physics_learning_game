using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NewBehaviourScript : MonoBehaviour
{
    public Text dialogText;
    public Text nameText;
    public int countOfSentences;
    public Animator boxAnim;
    public Animator startAnim;
    public int numberOfSentense;
    public bool c = false;
    public string Quiz;

    internal Queue<string> sentenses;
    private void Start()
    {
        sentenses = new Queue<string>();
    }
    public void StartDialog(Dialog dialog)
    {
        boxAnim.SetBool("BoxOpen", true);
        startAnim.SetBool("startOpen", false);

        nameText.text = dialog.name;
        sentenses.Clear();

        foreach (string sentense in dialog.sentenses)
        {
            sentenses.Enqueue(sentense);
        }
        DisplayNextSentence();
    }

    public void DisplayNextSentence()
    {
        
        if (sentenses.Count == 0)
        {
            EndDialog();
           
            return;
        }
        string sentence = sentenses.Dequeue();
        StopAllCoroutines();
        StartCoroutine(TypeSentence(sentence));
    }
    IEnumerator TypeSentence(string sentence)
    {
        dialogText.text = "";
        foreach (char letter in sentence.ToCharArray())
        {
            dialogText.text += letter;
            yield return null;
        }
    }
    public void EndDialog()
    {
        var s = new GoInAnotherLvl();
        boxAnim.SetBool("BoxOpen", false);
        s.ChangeScenes(Quiz);
    }


}
