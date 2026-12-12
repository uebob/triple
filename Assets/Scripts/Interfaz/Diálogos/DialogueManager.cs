using System.Collections;
using UnityEngine;
using TMPro;
using System;
using System.Diagnostics;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instancia;


    public GameObject panelDialogo;
    public TextMeshProUGUI textoDialogo;
    public TextMeshProUGUI textoNombre;
    public float velocidadEscritura = 0.05f;

    private string[] lineasActuales;
    private int indiceLinea;
    private bool escribiendo;
    private Action onDialogoTerminado;
    public bool isOnDialogue = false;

    AudioSource audioSource;
    public AudioClip clip;

    // Rango del pitch aleatorio
    public float pitchMinimo = 0.9f;
    public float pitchMaximo = 1.1f;

    void Start()
    {
        audioSource = gameObject.GetComponent<AudioSource>();
    }

    private void Awake()
    {
        if (Instancia == null) Instancia = this;
        else Destroy(gameObject);
    }

    public void IniciarDialogo(Dialogo dialogo, string nombre, Action callbackFinal = null)
    {
        isOnDialogue = true; 
        
        lineasActuales = dialogo.lineas;
        textoNombre.text = nombre;
        onDialogoTerminado = callbackFinal;
        indiceLinea = 0;
        
        panelDialogo.SetActive(true);
        StartCoroutine(EscribirLinea());
    }

    private void Update()
    {
        if (panelDialogo.activeInHierarchy && Input.GetMouseButtonDown(0))
        {
            if (escribiendo)
            {
                //dar clic salta al final
                StopAllCoroutines();
                textoDialogo.text = lineasActuales[indiceLinea];
                escribiendo = false;
            }
            else
            {
                SiguienteLinea();
            }
        }
    }

    private IEnumerator EscribirLinea()
    {
        escribiendo = true;
        textoDialogo.text = "";
        
        foreach (char letra in lineasActuales[indiceLinea].ToCharArray())
        {
            textoDialogo.text += letra;

            audioSource.pitch = UnityEngine.Random.Range(pitchMinimo, pitchMaximo);
            audioSource.PlayOneShot(clip);

            yield return new WaitForSeconds(velocidadEscritura);
        }
        
        escribiendo = false;
    }

    private void SiguienteLinea()
    {
        indiceLinea++;

        if (indiceLinea < lineasActuales.Length)
        {
            StartCoroutine(EscribirLinea());
        }
        else
        {
            panelDialogo.SetActive(false);
            //ejecuta codigo remoto
            isOnDialogue = false;
            onDialogoTerminado?.Invoke();
        }
    }
}