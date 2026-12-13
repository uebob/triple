using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject[] prefabs = new GameObject[3];

    public float alturaFijaY = 5.0f;
    
    public float minX = -10.0f;
    
    public float maxX = 10.0f;
    
    public float posicionZ = 0.0f;
    private int timer = 0;

    public int timerLimit = 40;
    void FixedUpdate()
    {
        if(!GameObject.FindWithTag("ManagerMinijuego1").GetComponent<ManagerMin2>().stopSpawn)
        {
            timer++;
            if (timer > timerLimit)
            {
                SpawnearObjetos();
                timer = 0;
            }
        }
    }

    void SpawnearObjetos()
    {
        
        int i = Random.Range(0, 10);
        if(GameObject.FindWithTag("GameManager").GetComponent<Timer>().timerPanel.activeSelf) i = 0;
        if(i > 8)
        {
            i = 2;
        }
        else if (i >= 5)
        {
            i = 1;
        }
        else
        {
            i = 0;
        }

            if (prefabs[i] != null)
            {
                
                float xAleatoria = Random.Range(minX, maxX);
                Vector3 posicionSpawn = new Vector3(xAleatoria, alturaFijaY, posicionZ);

                
                Instantiate(prefabs[i], posicionSpawn, Quaternion.identity);
            }
        
    }
}
