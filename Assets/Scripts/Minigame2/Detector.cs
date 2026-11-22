using UnityEngine;

public class Detector : MonoBehaviour
{
    [SerializeField] private ManagerMin2 manager;
    AudioSource audioSource;
    public AudioClip clip;

    // Rango del pitch aleatorio
    public float pitchMinimo = 0.9f;
    public float pitchMaximo = 1.1f;

    void Start()
    {
        audioSource = gameObject.GetComponent<AudioSource>();
    }
    
    void OnTriggerEnter2D(Collider2D collider)
    {
        if(GameObject.FindWithTag("ManagerMinijuego1").GetComponent<ManagerMin2>().stopSpawn) return;

        audioSource.pitch = Random.Range(pitchMinimo, pitchMaximo);
        audioSource.PlayOneShot(clip);
        
        Debug.Log("S");
        if (collider.gameObject.CompareTag("Naranjas"))
        {
            manager.naranjas++;
        }
        else if (collider.gameObject.CompareTag("Podridas"))
        {
            if(manager.naranjas > 0)
            {
                manager.naranjas--;
            }
        }
        

        Destroy(collider.gameObject);
    }
}