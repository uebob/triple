using UnityEngine;

public class DesplazamientoLateral : MonoBehaviour
{
    [SerializeField] private float distancia = 2f; 
    [HideInInspector] public int posActual = 0;
    AudioSource audioSource;
    public AudioClip clip;
    void Start()
    {
        audioSource = gameObject.GetComponent<AudioSource>();
    }

    public void MoverIzquierda()
    {
        if(DialogueManager.Instancia.isOnDialogue) return;

        if(posActual > -2)
        {
            transform.position += Vector3.left * distancia;
            posActual--;
            audioSource.pitch = 1f;
            audioSource.PlayOneShot(clip);
            return;
        }
        audioSource.pitch = 0.5f;
        audioSource.PlayOneShot(clip);
    }

    public void MoverDerecha()
    {
        if(DialogueManager.Instancia.isOnDialogue) return;
        
        if(posActual < 2)
        {
            transform.position += Vector3.right * distancia;
            posActual++;
            audioSource.pitch = 1f;
            audioSource.PlayOneShot(clip);
            return;
        }
        audioSource.pitch = 0.5f;
        audioSource.PlayOneShot(clip);
    }
}