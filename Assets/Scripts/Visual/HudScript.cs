using UnityEngine;

public class HudScript : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu;

    private void Awake()
    {
        
    }

    public void OpenPauseMenu()
    {
        Time.timeScale = 0f;
        pauseMenu.SetActive(true);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        GameSceneManager.Instance.RestartScene();
    }

    public void Resume()
    {
        Time.timeScale = 0f;
        pauseMenu?.SetActive(false);
    }
}
