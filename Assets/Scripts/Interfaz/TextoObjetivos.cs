using UnityEngine;
using TMPro;
using Unity.VisualScripting;
public class TextoObjetivos : MonoBehaviour
{
    public TMP_Text texto1;
    public TMP_Text texto2;
    public TMP_Text texto3;
    public TMP_Text texto4;
    public GameManager GM;
    void Update()
    {
        if(GM.completados[0]) texto1.fontStyle |= FontStyles.Strikethrough;
        if(GM.completados[1]) texto2.fontStyle |= FontStyles.Strikethrough;
        if(GM.completados[2]) texto3.fontStyle |= FontStyles.Strikethrough;
        if(GM.completados[3]) texto4.fontStyle |= FontStyles.Strikethrough;
    }
    void Start()
    {
        GM = GameObject.FindWithTag("GameManager").GetComponent<GameManager>();
    }
}
