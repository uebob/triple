using UnityEngine;
// Fíjate que hemos quitado el "using UnityEngine.Events"

public enum NPC{
    Patatas, Paella, Rosquilletas, Naranjas
}
public class NPCInteractivo : MonoBehaviour
{
    
    //variables especificas del NPC
    public string nombre = "???";
    public Dialogo dialogoPorDefecto;
    public Dialogo dialogoMisionCompletada;
    public string sceneChangeName = null;
    AudioSource audioSource;
    public AudioClip clip;
    public NPC tipo;
    void Start()
    {
        audioSource = gameObject.GetComponent<AudioSource>();
    }

    private void OnMouseUp()
    {
        bool checkforpause = GameObject.FindWithTag("PauseMenu").GetComponent<PausarMenu>().pausado;
        if(DialogueManager.Instancia.isOnDialogue || checkforpause) return;

        audioSource.PlayOneShot(clip);

        Dialogo dialogoAUsar;

        if ((tipo==NPC.Paella && DialogueManager.Instancia.gameObject.GetComponent<GameManager>().completados[0]) || 
            (tipo==NPC.Naranjas && DialogueManager.Instancia.gameObject.GetComponent<GameManager>().completados[1]) ||
            (tipo==NPC.Rosquilletas && DialogueManager.Instancia.gameObject.GetComponent<GameManager>().completados[2]) ||
            (tipo==NPC.Patatas && DialogueManager.Instancia.gameObject.GetComponent<GameManager>().completados[3]))
        {
            dialogoAUsar = dialogoMisionCompletada;
        }
        else
        {
            dialogoAUsar = dialogoPorDefecto;
        }
        DialogueManager.Instancia.IniciarDialogo(dialogoAUsar, nombre, AccionesAlTerminar);
    }

    private void AccionesAlTerminar()
    {
        var c = DialogueManager.Instancia.GetComponent<GameManager>().completados;
        bool completado = (tipo == NPC.Paella && c[0]) || (tipo == NPC.Naranjas && c[1])
                    || (tipo == NPC.Rosquilletas && c[2]) || (tipo == NPC.Patatas && c[3]);

        if (!string.IsNullOrEmpty(sceneChangeName) && !completado)
            GameObject.FindWithTag("GameManager").GetComponent<SceneChanger>().ChangeScene(sceneChangeName);
    }
}