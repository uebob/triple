using UnityEngine;

public class NaranjaCaida : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    
    public float velocidadCaida = 5f;

    
    public float alturaLimite = -4f;

    public float intervaloCambio = 0.3f; 
    private float temporizador = 0f;
    private bool estadoPositivo = true;


    void Update()
    {
        

        // Comprueba si el objeto ya pasó o llegó a la altura límite
        if (transform.position.y <= alturaLimite)
        {
            // Ajusta la posición exacta para que no se pase del límite
            transform.position = new Vector3(transform.position.x, alturaLimite, transform.position.z);
            Destroy(gameObject);
            
        }
        else
        {
            // Mueve el objeto hacia abajo constantemente
            transform.Translate(Vector3.down * velocidadCaida * Time.deltaTime);

            temporizador += Time.deltaTime;
            if (temporizador >= intervaloCambio)
            {
                temporizador = 0f;
                estadoPositivo = !estadoPositivo;
                
                float angulo = estadoPositivo ? 5f : -5f;
                transform.rotation = Quaternion.Euler(0f, 0f, angulo);
            }
        
        }
    }
    
}
