using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instancia;

    [Header("UI")]
    public GameObject panelDialogo;
    public TextMeshProUGUI textoDialogo;
    public TextMeshProUGUI textoNombre;
    public Image imagenRetrato;

    [Header("Escritura")]
    public float velocidadEscritura = 0.05f;

    [Header("Audio")]
    public AudioClip clip;
    public float pitchMinimo = 0.9f;
    public float pitchMaximo = 1.1f;

    public bool isOnDialogue = false;

    private AudioSource audioSource;
    private string[] lineasActuales;
    private int indiceLinea;
    private bool escribiendo;
    private Action onDialogoTerminado;

    private void Awake()
    {
        if (Instancia == null) Instancia = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (!panelDialogo.activeInHierarchy || !Input.GetMouseButtonDown(0)) return;

        if (escribiendo) CompletarLinea();
        else SiguienteLinea();
    }

    public void IniciarDialogo(Dialogo dialogo, string nombre, Action callbackFinal = null)
    {
        StopAllCoroutines(); // por si había otro diálogo escribiéndose

        isOnDialogue = true;
        lineasActuales = dialogo.lineas;
        indiceLinea = 0;
        onDialogoTerminado = callbackFinal;

        textoNombre.text = nombre;
        MostrarRetrato(dialogo.retrato);

        panelDialogo.SetActive(true);
        StartCoroutine(EscribirLinea());
    }

    private void MostrarRetrato(Sprite retrato)
    {
        if (imagenRetrato == null) return;

        imagenRetrato.sprite = retrato;
        imagenRetrato.preserveAspect = true;
        imagenRetrato.gameObject.SetActive(retrato != null);
    }

    private IEnumerator EscribirLinea()
    {
        escribiendo = true;
        textoDialogo.text = "";

        foreach (char letra in lineasActuales[indiceLinea])
        {
            textoDialogo.text += letra;

            audioSource.pitch = UnityEngine.Random.Range(pitchMinimo, pitchMaximo);
            audioSource.PlayOneShot(clip);

            yield return new WaitForSeconds(velocidadEscritura);
        }

        escribiendo = false;
    }

    //dar clic mientras escribe salta al final de la línea
    private void CompletarLinea()
    {
        StopAllCoroutines();
        textoDialogo.text = lineasActuales[indiceLinea];
        escribiendo = false;
    }

    private void SiguienteLinea()
    {
        indiceLinea++;

        if (indiceLinea < lineasActuales.Length) StartCoroutine(EscribirLinea());
        else TerminarDialogo();
    }

    private void TerminarDialogo()
    {
        panelDialogo.SetActive(false);
        imagenRetrato.gameObject.SetActive(false);
        isOnDialogue = false;
        onDialogoTerminado?.Invoke();
    }
}