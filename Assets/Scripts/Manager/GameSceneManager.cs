using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameScene
{
    MainMenu,
    LevelSelection,
    Level1,
    Level2
}

public class GameSceneManager : MonoBehaviour
{
    public static GameSceneManager Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

   
    public void ChangeScene(GameScene scene)
    {
        SceneManager.LoadScene(scene.ToString());
    }

    public void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }   
}