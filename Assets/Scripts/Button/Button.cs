using UnityEngine;

public class Button : MonoBehaviour
{
    public void ChangeSceneButton(int sceneIndex)
    {
        GameScene scene = (GameScene)sceneIndex;
        GameSceneManager.Instance.ChangeScene(scene);
    }

    public void RestartButton()
    {
        GameSceneManager.Instance.RestartScene();
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
}