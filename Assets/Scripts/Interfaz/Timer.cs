using TMPro;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Ponlo en un objeto que esté siempre activo (por ejemplo, el Canvas)
public class Timer : MonoBehaviour
{
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private GameObject timerPanel; // el Image padre del texto
    [SerializeField] private bool startOnAwake = false;

    private float elapsedTime;
    private bool isRunning;

    public float ElapsedTime => elapsedTime;
    public bool IsRunning => isRunning;

    private void Awake()
    {
        timerPanel.SetActive(false);
        UpdateText();
        if (startOnAwake) StartTimer();
    }

    private void Update()
    {
        if (TogglePressed()) TogglePanel();

        if (!isRunning) return;

        elapsedTime += Time.deltaTime;
        UpdateText();
    }

    // Inicia el timer, o lo reanuda si estaba detenido
    public void StartTimer()
    {
        isRunning = true;
    }

    // Detiene el timer y conserva el tiempo en pantalla
    public void StopTimer()
    {
        isRunning = false;
    }

    // Detiene el timer y lo devuelve a cero
    public void ResetTimer()
    {
        isRunning = false;
        elapsedTime = 0f;
        UpdateText();
    }

    // Muestra u oculta el panel del timer
    public void TogglePanel()
    {
        if (timerPanel != null) timerPanel.SetActive(!timerPanel.activeSelf);
    }

    private bool TogglePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.f2Key.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.F2);
#endif
    }

    private void UpdateText()
    {
        if (timerText == null) return;

        int totalCentis = Mathf.FloorToInt(elapsedTime * 100f);
        int minutes = totalCentis / 6000;
        int seconds = (totalCentis / 100) % 60;
        int centis = totalCentis % 100;

        timerText.text = $"{minutes:00}:{seconds:00}.{centis:00}";
    }
}