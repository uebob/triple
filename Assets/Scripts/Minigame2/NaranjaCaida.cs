using System.Collections;
using UnityEngine;

public class NaranjaCaida : MonoBehaviour
{
    public float velocidadCaida = 5f;
    public float alturaLimite = -4f;
    public float intervaloCambio = 0.3f;
    public float duracionEncogimiento = 0.3f;

    private float temporizador = 0f;
    private bool estadoPositivo = true;
    private bool desapareciendo = false;

    void Update()
    {
        // Si ya se está encogiendo, no hace nada más
        if (desapareciendo) return;

        // Comprueba si el objeto ya pasó o llegó a la altura límite
        if (transform.position.y <= alturaLimite)
        {
            // Ajusta la posición exacta para que no se pase del límite
            transform.position = new Vector3(transform.position.x, alturaLimite, transform.position.z);
            StartCoroutine(EncogerYDestruir());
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

    private IEnumerator EncogerYDestruir()
    {
        desapareciendo = true;

        // Desactiva la colisión
        BoxCollider2D colisionador = GetComponent<BoxCollider2D>();
        if (colisionador != null) colisionador.enabled = false;

        // Si tiene Rigidbody2D, evita que la física siga moviéndolo
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.simulated = false;

        Vector3 escalaInicial = transform.localScale;
        float tiempo = 0f;

        while (tiempo < duracionEncogimiento)
        {
            tiempo += Time.deltaTime;
            float progreso = tiempo / duracionEncogimiento;
            transform.localScale = Vector3.Lerp(escalaInicial, Vector3.zero, progreso);
            yield return null; // Espera al siguiente frame
        }

        Destroy(gameObject);
    }
}