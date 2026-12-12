using UnityEngine;

public class Rodillo : MonoBehaviour
{
    private Camera camara;

    void Start()
    {
        camara = Camera.main;
    }

    void Update()
    {
        GameObject menuObject = GameObject.FindWithTag("PauseMenu");
        PausarMenu pauseMenu = menuObject != null ? menuObject.GetComponent<PausarMenu>() : null;

        bool isPaused = pauseMenu != null && pauseMenu.pausado;
        bool isOnDialogue = DialogueManager.Instancia != null && DialogueManager.Instancia.isOnDialogue;

        if (isPaused || isOnDialogue) return;
        
        Vector3 posicionRaton = camara.ScreenToWorldPoint(Input.mousePosition);
        posicionRaton.z = 0f;
        transform.position = posicionRaton;
    }
}