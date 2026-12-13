using UnityEngine;
using System.Collections;
public class Patatas : MonoBehaviour
{
    public Sprite[] estados;
    public int delay = 10;
    public int estadoActual = 0;
    public ManagerMinijuego4 manager4;
    AudioSource audioSource;
    public AudioClip removerClip;

    private bool estaRemoviendo = false;
    void Start()
    {
        audioSource = gameObject.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(GameObject.FindWithTag("ManagerMinijuego1").GetComponent<ManagerMinijuego4>().actualizar)
        {
            if (!estaRemoviendo)
        {
            gameObject.GetComponent<SpriteRenderer>().sprite = estados[estadoActual];
        }
        }
        
        
        
    }
    IEnumerator Cocinar()
    {
        manager4.cocinado = false;
        yield return new WaitForSeconds(delay);
        estadoActual++;
       
        
        yield return new WaitForSeconds(delay);
        estadoActual++;
        
        manager4.cocinado = true;
        yield return new WaitForSeconds(delay);
         manager4.cocinado = false;
         estadoActual++;
        
    }
    public void removerPatatas()
    {
        GameObject menuObject = GameObject.FindWithTag("PauseMenu");
        PausarMenu pauseMenu = menuObject != null ? menuObject.GetComponent<PausarMenu>() : null;

        bool isPaused = pauseMenu != null && pauseMenu.pausado;
        bool isOnDialogue = DialogueManager.Instancia != null && DialogueManager.Instancia.isOnDialogue;

        if (isPaused || isOnDialogue) return;

        audioSource.PlayOneShot(removerClip);
        estaRemoviendo = true;
        gameObject.GetComponent<SpriteRenderer>().sprite = estados[4];
        StartCoroutine(Esperar());
    }
    IEnumerator Esperar()
    {
        yield return new WaitForSeconds(2);
        estaRemoviendo = false;
    }

    public void EmpezarCocinar()
    {
        StartCoroutine(Cocinar());
    }
    
}
