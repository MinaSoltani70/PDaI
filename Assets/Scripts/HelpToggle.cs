using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[DefaultExecutionOrder(-40)]
public class HelpToggle : MonoBehaviour
{
    [SerializeField] private GameObject instructionsText;
    [SerializeField] private PlayerUIMode playerUIMode;

    private bool isHelpOpen;
    private float previousTimeScale;

    private void Start()
    {
        if (instructionsText != null)
            instructionsText.SetActive(false);
    }

    private void Update()
    {
#if ENABLE_INPUT_SYSTEM
        bool hPressed = Keyboard.current != null &&
            Keyboard.current.hKey.wasPressedThisFrame;
#else
        bool hPressed = Input.GetKeyDown(KeyCode.H);
#endif

        if (!hPressed || instructionsText == null ||
            playerUIMode == null)
            return;

        if (isHelpOpen)
        {
            CloseHelp();
        }
        else if (!playerUIMode.InUI && Time.timeScale > 0f)
        {
            OpenHelp();
        }
    }

    private void OpenHelp()
    {
        isHelpOpen = true;

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        playerUIMode.EnterUI();
        instructionsText.SetActive(true);
    }

    private void CloseHelp()
    {
        if (!isHelpOpen)
            return;

        isHelpOpen = false;
        instructionsText.SetActive(false);

        Time.timeScale = previousTimeScale;
        playerUIMode.ExitUI();
    }

    private void OnDisable()
    {
        if (isHelpOpen)
            CloseHelp();
    }
}