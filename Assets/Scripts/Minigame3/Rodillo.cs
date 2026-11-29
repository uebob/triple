using UnityEngine;

public class Rodillo : MonoBehaviour
{
    private Camera camara;

    void Start()
    {
        camara = Camera.main;
    }

    void Update()
    {
        Vector3 posicionRaton = camara.ScreenToWorldPoint(Input.mousePosition);
        posicionRaton.z = 0f;
        transform.position = posicionRaton;
    }
}