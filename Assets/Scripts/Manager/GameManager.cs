using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

public enum GameState { Normal, Blueprint, LevelComplete }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public static event Action<GameState> StateChanged;

    public GameState State { get; private set; } = GameState.Normal;
    public bool IsPlaying => State == GameState.Normal;
    private GameScene nextScene;

    private void Awake() => Instance = this;
    private void Start() => CircuitSolver.Refresh();
    private void Update()
    {
        if (State == GameState.LevelComplete) return;
        if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame) SetState(State == GameState.Normal ? GameState.Blueprint : GameState.Normal);
    }

    public void SetState(GameState next)
    {
        if (State == next) return;
        State = next;
        if (next == GameState.Blueprint) DOTween.PauseAll();
        if (next == GameState.Normal)
        {
            DOTween.PlayAll();
            CircuitSolver.Refresh();
        }
        if (next == GameState.LevelComplete)
        {
            Debug.Log("mulai transisi sini");
            GameSceneManager.Instance.ChangeScene(nextScene);
        }
        StateChanged?.Invoke(next);
    }

    public void CompleteLevel(GameScene sceneEnum)
    {
        nextScene = sceneEnum;
        SetState(GameState.LevelComplete);
    }
}