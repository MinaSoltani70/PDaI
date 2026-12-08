using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[DefaultExecutionOrder(-50)]
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private PlayerUIMode playerUIMode;

    private bool isPaused;
    private bool isStartMenuOpen;
    private float previousTimeScale;

    private void Start()
    {
        pausePanel.SetActive(false);

        isStartMenuOpen = true;
        startPanel.SetActive(true);

        FreezeGame();
    }

    private void Update()
    {
        if (isStartMenuOpen)
            return;

#if ENABLE_INPUT_SYSTEM
        bool escapePressed = Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        bool escapePressed = Input.GetKeyDown(KeyCode.Escape);
#endif

        if (!escapePressed)
            return;

        if (isPaused)
            ResumeGame();
        else if (!playerUIMode.InUI)
            PauseGame();
    }

    public void StartGame()
    {
        if (!isStartMenuOpen)
            return;

        isStartMenuOpen = false;
        startPanel.SetActive(false);
        UnfreezeGame();
    }

    public void PauseGame()
    {
        if (isPaused || isStartMenuOpen || playerUIMode.InUI)
            return;

        isPaused = true;
        FreezeGame();
        pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        if (!isPaused)
            return;

        isPaused = false;
        pausePanel.SetActive(false);
        UnfreezeGame();
    }

    private void FreezeGame()
    {
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        playerUIMode.EnterUI();
    }

    private void UnfreezeGame()
    {
        Time.timeScale = previousTimeScale;
        playerUIMode.ExitUI();
    }

    public void QuitGame()
    {
        SaveManager saveManager =
            FindFirstObjectByType<SaveManager>();

        if (saveManager != null)
            saveManager.Save();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnDisable()
    {
        if (isPaused || isStartMenuOpen)
        {
            isPaused = false;
            isStartMenuOpen = false;
            UnfreezeGame();
        }
    }
}