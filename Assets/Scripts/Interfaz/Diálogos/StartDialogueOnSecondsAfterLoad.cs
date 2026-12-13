using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartDialogueOnSecondsAfterLoad : MonoBehaviour
{
    [SerializeField] float seconds;
    [SerializeField] Dialogo dialogo;
    [SerializeField] string nombre;
    public bool isEndingSequence;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(StartDialogue(seconds));
    }

    IEnumerator StartDialogue(float sec)
    {
        if(!isEndingSequence)
        {
            GameObject.FindWithTag("GameManager").GetComponent<Timer>().ResetTimer();
            GameObject.FindWithTag("GameManager").GetComponent<Timer>().StartTimer();
        }
        else
        GameObject.FindWithTag("GameManager").GetComponent<Timer>().StopTimer();

        yield return new WaitForSeconds(sec);
        DialogueManager.Instancia.IniciarDialogo(dialogo, nombre, AccionesAlTerminar);
    }

    void AccionesAlTerminar()
    {
        if(!isEndingSequence)
        GameObject.FindWithTag("GameManager").GetComponent<SceneChanger>().ChangeScene("SampleScene");
        else
        GameObject.FindWithTag("GameManager").GetComponent<SceneChanger>().ChangeScene("CreditsScene");
    }
}
