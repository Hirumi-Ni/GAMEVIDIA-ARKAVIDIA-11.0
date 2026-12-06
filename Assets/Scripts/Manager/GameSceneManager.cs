using System.Collections;
using MaskTransitions;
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
    Level10 = 11,
    Cutscene = 12
}

public class GameSceneManager : MonoBehaviour
{
    public static GameSceneManager Instance;

    [SerializeField] private float cooldown = 1.5f;
    private bool isChangingScene;
    public int CurrentSceneIndex => (int)System.Enum.Parse(typeof(GameScene), UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AudioManager.Instance?.UpdateBGM();
    }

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
        if (isChangingScene) return;
        StartCoroutine(LoadRoutine(scene.ToString()));
    }

    public void RestartScene()
    {
        if (isChangingScene) return;
        StartCoroutine(LoadRoutine(SceneManager.GetActiveScene().name));
    }

    private IEnumerator LoadRoutine(string sceneName)
    {
        isChangingScene = true;

        if (TransitionManager.Instance != null) TransitionManager.Instance.LoadLevel(sceneName);
        else SceneManager.LoadScene(sceneName);

        yield return new WaitForSecondsRealtime(cooldown);

        isChangingScene = false;
    }
}