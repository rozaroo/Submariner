using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject pauseCanvas;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject controlsPanel;

    [Header("Input Settings")]
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private string pauseActionName = "Pause";
    
    [Header("Pause Blur")]
    [SerializeField] private Material pauseBlurMaterial;
    [SerializeField] private string blurTextureProperty = "Gameplay Camera Texture"; 
    private RenderTexture _pauseSnapshot;
    
    private InputAction pauseAction;
    
    private PlayerCharacter _player;

    private bool _isPaused = false;
    private bool _isResuming;
    private bool _isPausing;

    private void Awake()
    {
        if (playerInput == null) playerInput = FindFirstObjectByType<PlayerInput>();
        if (playerInput != null)
        {
            pauseAction = playerInput.actions.FindAction("UI/" + pauseActionName);
            _player = playerInput.GetComponent<PlayerCharacter>();
        }
    }

    private void OnEnable()
    {
        if (pauseAction != null)
        {
            pauseAction.Enable();
            pauseAction.performed += OnPausePerformed;
        }
    }

    private void OnDisable()
    {
        if (pauseAction != null)
        {
            pauseAction.performed -= OnPausePerformed;
            pauseAction.Disable();
        }
    }

    private void Start()
    {
        if (pauseCanvas != null) pauseCanvas.SetActive(false);
    }
    private void OnPausePerformed(InputAction.CallbackContext context)
    {
        if (_isResuming || _isPausing) return;
        if (SceneTransitionManager.IsTransitioning) return;

        if (_isPaused)
        {
            if (controlsPanel != null && controlsPanel.activeSelf) ShowPausePanel();
            else Resume();
        }
        else
        {
            if (Time.timeScale == 0f) return;
            Pause();
        }
    }

    private void Resume()
    {
        if (!_isPaused || _isResuming) return;

        pauseCanvas.SetActive(false);
        ShowPausePanel();
        _isPaused = false;
        StartCoroutine(RestoreInputRoutine());
    }
    
    private System.Collections.IEnumerator RestoreInputRoutine()
    {
        _isResuming = true;

        yield return null;
        while (pauseAction != null && pauseAction.IsPressed()) yield return null;

        PlayerGameplayState state = _player != null ? _player.CurrentGameplayState : null;
        string map = state != null ? state.ExpectedActionMap : "Player";
        CursorLockMode lockMode = state != null ? state.ExpectedLockMode : CursorLockMode.Locked;
        bool cursorVisible = state != null && state.ExpectedCursorVisible;

        playerInput.SwitchCurrentActionMap(map);
        if (pauseAction != null) pauseAction.Enable();

        Time.timeScale = 1f;

        Cursor.lockState = lockMode;
        Cursor.visible = cursorVisible;
        if (lockMode == CursorLockMode.Locked)
        {
            yield return null;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        _isResuming = false;
    }

    private System.Collections.IEnumerator ForceCursorLock()
    {
        yield return null; // Wait one frame
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Pause()
    {
        if (playerInput == null || _isPaused) return;
        _isPaused = true;
        _isPausing = true;
        StartCoroutine(PauseRoutine());
    }
    
    private System.Collections.IEnumerator PauseRoutine()
    {
        yield return new WaitForEndOfFrame();

        if (_pauseSnapshot == null || _pauseSnapshot.width != Screen.width || _pauseSnapshot.height != Screen.height)
        {
            if (_pauseSnapshot != null) _pauseSnapshot.Release();
            _pauseSnapshot = new RenderTexture(Screen.width, Screen.height, 0);
        }
        ScreenCapture.CaptureScreenshotIntoRenderTexture(_pauseSnapshot);
        pauseBlurMaterial.SetTexture(blurTextureProperty, _pauseSnapshot);

        playerInput.SwitchCurrentActionMap("UI");
        ShowPausePanel();
        pauseCanvas.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        _isPausing = false;
    }

    public void ShowControls()
    {
        if (!_isPaused || pausePanel == null || controlsPanel == null) return;
        pausePanel.SetActive(false);
        controlsPanel.SetActive(true);
    }

    public void ShowPausePanel()
    {
        if (controlsPanel != null) controlsPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneTransitionManager.Instance.LoadSceneWithFade("MainMenu");
    }

    private void OnDestroy()
    {
        if (_pauseSnapshot != null) _pauseSnapshot.Release();
    }
    
    public void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
