using System.Diagnostics;
using UnityEngine;

public class PausarMenu : MonoBehaviour
{
    public GameObject pauseMenu;
    public GameObject pauseButton;
    AudioSource audioSource;
    public AudioClip clip;
    public bool pausado;
    void Start()
    {
        audioSource = gameObject.GetComponent<AudioSource>();
        pausado = false;
    }

    public void PausarGame()
    {
        if(DialogueManager.Instancia.isOnDialogue ) return;
        audioSource.PlayOneShot(clip);

        pauseButton.SetActive(false);

        pauseMenu.SetActive(true);

        pausado = true;
    }

    public void SeguirGame()
    {
        
        audioSource.PlayOneShot(clip);
        pauseButton.SetActive(true);
        pausado = false;
        pauseMenu.SetActive(false);
    }

    public void SalirGame()
    {
        audioSource.PlayOneShot(clip);
        GameObject.FindWithTag("GameManager").GetComponent<SceneChanger>().ChangeScene("MainMenu");
    }
}
