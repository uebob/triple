using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class ManagerMinijuego4 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public bool cocinado = false;

    public GameObject botonRemover;

    public GameObject botonSacar;
    public int removerDelay = 3;

    public GameObject patatas;
    public Dialogo dialogoQuemadas;
    public Dialogo dialogoCocinadas;
    public Dialogo dialogoDemasiadoPronto;
    public Dialogo dialogoIntro;
    public bool actualizar = true;

    private Coroutine cooldownSacar;

    void Start()
    {
        if (!botonSacar.activeSelf) botonSacar.SetActive(true);

        DialogueManager.Instancia.IniciarDialogo(dialogoIntro, "Mercedes", EmpezarTimer);
    }

    void Win()
    {
        DialogueManager.Instancia.IniciarDialogo(dialogoCocinadas, "Mercedes", AccionesAlTerminar);
    }

    void Lose(Dialogo dialogo)
    {
        DialogueManager.Instancia.IniciarDialogo(dialogo, "Mercedes", AccionesAlPerder);
    }

    public void Sacar()
    {
        if (cocinado)
        {
            actualizar = false;
            Win();
        }
        else
        {
            Dialogo dialogo = null;
            actualizar = false;

            if (GameObject.FindWithTag("Patatas").GetComponent<Patatas>().estadoActual <= 1) dialogo = dialogoDemasiadoPronto;
            if (GameObject.FindWithTag("Patatas").GetComponent<Patatas>().estadoActual > 2) dialogo = dialogoQuemadas;
            Lose(dialogo);
        }
    }

    IEnumerator RemoverCount()
    {
        yield return new WaitForSeconds(removerDelay);
        botonSacar.SetActive(false);
        cooldownSacar = null;
    }

    private void ReiniciarCooldownSacar()
    {
        DetenerCooldownSacar();
        cooldownSacar = StartCoroutine(RemoverCount());
    }

    private void DetenerCooldownSacar()
    {
        if (cooldownSacar != null)
        {
            StopCoroutine(cooldownSacar);
            cooldownSacar = null;
        }
    }

    public IEnumerator CorutinaRemover()
    {
        DetenerCooldownSacar(); // cancela la cuenta anterior nada más hacer clic
        botonRemover.SetActive(false);
        patatas.GetComponent<Patatas>().removerPatatas();

        yield return new WaitForSeconds(2);

        botonSacar.SetActive(true);
        botonRemover.SetActive(true);
        ReiniciarCooldownSacar(); // empieza de cero
    }

    public void Remover()
    {
        StartCoroutine(CorutinaRemover());
    }

    private void AccionesAlTerminar()
    {
        GameObject.FindWithTag("GameManager").GetComponent<GameManager>().completados[3] = true;
        GameObject.FindWithTag("GameManager").GetComponent<SceneChanger>().ChangeScene("SampleScene");
    }

    private void AccionesAlPerder()
    {
        GameObject.FindWithTag("GameManager").GetComponent<SceneChanger>().ChangeScene("Minigame4");
    }

    public void EmpezarTimer()
    {
        ReiniciarCooldownSacar();
        GameObject.FindWithTag("Patatas").GetComponent<Patatas>().EmpezarCocinar();
    }
}