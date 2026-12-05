using UnityEngine;

public class HudScript : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu;

    private void Awake()
    {
        
    }

    public void BackButton()
    {
        GameSceneManager.Instance.ChangeScene(GameScene.LevelSelect);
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
        Time.timeScale = 1f;
        pauseMenu?.SetActive(false);
    }
}
