using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class ManagerMin2 : MonoBehaviour
{
    public TextMeshProUGUI textoNaranjas;
    public int naranjas = 0;
    public Dialogo dialogoFinal;

    public Dialogo dialogoInicial;
    private bool won = false;
    public bool stopSpawn = true;

    

    void Update()
    {   
        
            textoNaranjas.text = "Naranjas: "+ naranjas + "/15";
            if (naranjas >= 15)
            {
            stopSpawn=true;
            if(!won)
            Win();
            }
        
        
    }

    void Win()
    {
        if(!DialogueManager.Instancia.isOnDialogue)
        {
            DialogueManager.Instancia.IniciarDialogo(dialogoFinal, "Laia", AccionesAlTerminar);
            won=true;
        }
    }

    private void AccionesAlTerminar()
    {
        GameObject.FindWithTag("GameManager").GetComponent<GameManager>().completados[1] = true;
        GameObject.FindWithTag("GameManager").GetComponent<SceneChanger>().ChangeScene("SampleScene");
    }

    void Start()
    {
        DialogueManager.Instancia.IniciarDialogo(dialogoInicial, "Laia", Ya);
    }

    void Ya()
    {
        stopSpawn = false;
    }
}
