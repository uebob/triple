using UnityEngine;

public class FoodCompleteed : MonoBehaviour
{
    public NPC tipo;

    private SpriteRenderer spriteRenderer;
    private GameManager gameManager;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        gameManager = GameObject.FindWithTag("GameManager").GetComponent<GameManager>();

        spriteRenderer.enabled = false;
    }

    void Update()
    {
        spriteRenderer.enabled =
            (tipo == NPC.Paella && gameManager.completados[0]) ||
            (tipo == NPC.Naranjas && gameManager.completados[1]) ||
            (tipo == NPC.Rosquilletas && gameManager.completados[2]) ||
            (tipo == NPC.Patatas && gameManager.completados[3]);
    }
}