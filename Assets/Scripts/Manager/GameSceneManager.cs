using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameScene
{
    MainMenu = 0,
    LevelSelect = 1,
    Level1 = 2,
    Level2 = 3,
    Level3 = 4,
    Level4 = 5,
    Level5 = 6,
    Level6 = 7,
    Level7 = 8,
    Level8 = 9,
    Level9 = 10,
    Level10 = 11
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