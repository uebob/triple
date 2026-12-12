using System;
using UnityEngine;

public class Minigame3Manager : MonoBehaviour
{
    public GameObject[] prefabRosquilletas;
    public Dialogo dialogoFaltaAmasar;
    public Dialogo dialogoPerdido;
    public Dialogo dialogoGanado;
    public Dialogo dialogoIntro;
    private bool won = false;
    bool preparado = false;

    void Start()
    {
        prefabRosquilletas = GameObject.FindGameObjectsWithTag("Rosquilleta");
        DialogueManager.Instancia.IniciarDialogo(dialogoIntro, "Ximo", Comenzar);
    }

    public void Cocinar()
    {
        if(PuedeCocinar())
        {
            if(!won)
            Win();
        }
    }

    bool PuedeCocinar()
    {
        if(!preparado) return false;
        bool checkedfornolistas = false;

        Rosquilleta rosquilleta;
        foreach(GameObject prefabRosquilleta in prefabRosquilletas)
        {
            rosquilleta = prefabRosquilleta.GetComponent<Rosquilleta>();
            if(rosquilleta.estaRota)
            {
                Lose();
                return false;
            }
            
        }

        bool veredicto = true;
        foreach(GameObject prefabRosquilleta in prefabRosquilletas)
        {
            rosquilleta = prefabRosquilleta.GetComponent<Rosquilleta>();   
            if(!rosquilleta.estaLista && !checkedfornolistas)
            {
                DialogueManager.Instancia.IniciarDialogo(dialogoFaltaAmasar, "Ximo", null);
                veredicto=false;
                checkedfornolistas = true;
            }
        }

        return veredicto;
    }

    void Lose()
    {
        DialogueManager.Instancia.IniciarDialogo(dialogoPerdido, "Ximo", AccionesAlPerder);
    }

    private void AccionesAlPerder()
    {
        GameObject.FindWithTag("GameManager").GetComponent<SceneChanger>().ChangeScene("Minigame3");
    }

    void Win()
    {
        DialogueManager.Instancia.IniciarDialogo(dialogoGanado, "Ximo", AccionesAlGanar);
    }

    private void AccionesAlGanar()
    {
        GameObject.FindWithTag("GameManager").GetComponent<GameManager>().completados[2] = true;
        GameObject.FindWithTag("GameManager").GetComponent<SceneChanger>().ChangeScene("SampleScene");
    }

    private void Comenzar()
    {
        preparado = true;
    }
}
