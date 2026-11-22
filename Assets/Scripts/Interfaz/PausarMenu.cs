using System.Diagnostics;
using UnityEngine;

public class PausarMenu : MonoBehaviour
{
    public GameObject pauseMenu;
    public GameObject pauseButton;
    AudioSource audioSource;
    public AudioClip clip;
    void Start()
    {
        audioSource = gameObject.GetComponent<AudioSource>();
    }

    public void PausarGame()
    {
        audioSource.PlayOneShot(clip);

        pauseButton.SetActive(false);

        pauseMenu.SetActive(true);
    }

    public void SeguirGame()
    {
        
        audioSource.PlayOneShot(clip);
        pauseButton.SetActive(true);

        pauseMenu.SetActive(false);
    }

    public void SalirGame()
    {
        audioSource.PlayOneShot(clip);
        GameObject.FindWithTag("GameManager").GetComponent<SceneChanger>().ChangeScene("MainMenu");
    }
}
