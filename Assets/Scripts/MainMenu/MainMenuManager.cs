using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject mainCanvas;
    [SerializeField] private GameObject controlsCanvas;
    [SerializeField] private GameObject hardModeButton;

    private bool isTransitioning = false; 
    
    public void ShowControls() => SetControlsVisible(true);

    public void CloseControls() => SetControlsVisible(false);

    private void SetControlsVisible(bool visible)
    {
        if (isTransitioning || mainCanvas == null || controlsCanvas == null) return;
        mainCanvas.SetActive(!visible);
        controlsCanvas.SetActive(visible);
    }

    private void Start()
    {
        if (hardModeButton != null)
            hardModeButton.SetActive(HardModeSettings.IsUnlocked);
    }
    
    public void PlayGame()
    {
        if (isTransitioning) 
        {
            return; 
        }
        
        isTransitioning = true;

        StopMusic();
        
        if (HardModeSettings.IsUnlocked && HardModeSettings.IsEnabled)
        {
            SceneTransitionManager.Instance.LoadSceneWithFade("InteriorSubmarine");
        }
        else
        {
            SceneTransitionManager.Instance.LoadSceneWithFade("Cinematic");
        }
    }

    public void BackToMainMenu()
    {
        if (isTransitioning) return;
        isTransitioning = true;

        StopMusic();
        SceneTransitionManager.Instance.LoadSceneWithFade("MainMenu");
    }

    private void StopMusic()
    {
        // AkSoundEngine.PostEvent("Stop_BackgroundSubmarineMFX", gameObject);
        // Not Used RN
    }

    public void QuitGame()
    {
        if (isTransitioning) return;
        isTransitioning = true;

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
