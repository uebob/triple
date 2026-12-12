using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Minijuego1Manager : MonoBehaviour
{
    public TextMeshProUGUI textoVidas;
    public int vidas = 3;
    [HideInInspector] public int correctas = 0;
    public int objetivos = 5;
    public Dialogo dialogoInicial;
    public Dialogo dialogoFinal;
    public Dialogo dialogoPerder;
    private bool terminado = false;

    void Start()
    {
        DialogueManager.Instancia.IniciarDialogo(dialogoInicial, "Vicent");
    }

    void Update()
    {
        textoVidas.text = "Vidas: " + vidas;

        // Si ya terminó, o hay un diálogo abierto, no hacemos nada
        if (terminado || DialogueManager.Instancia.isOnDialogue) return;

        if (vidas <= 0)
        {
            Lose();
        }
        else if (correctas >= objetivos)
        {
            Win();
        }
    }

    void Win()
    {
        terminado = true;
        DialogueManager.Instancia.IniciarDialogo(dialogoFinal, "Vicent", AccionesAlTerminar);
    }

    void Lose()
    {
        terminado = true;
        DialogueManager.Instancia.IniciarDialogo(dialogoPerder, "Vicent", AccionesAlPerder);
    }

    private void AccionesAlTerminar()
    {
        GameObject.FindWithTag("GameManager").GetComponent<GameManager>().completados[0] = true;
        GameObject.FindWithTag("GameManager").GetComponent<SceneChanger>().ChangeScene("SampleScene");
    }

    private void AccionesAlPerder()
    {
        GameObject.FindWithTag("GameManager").GetComponent<SceneChanger>().ChangeScene("Minigame1");
    }
}