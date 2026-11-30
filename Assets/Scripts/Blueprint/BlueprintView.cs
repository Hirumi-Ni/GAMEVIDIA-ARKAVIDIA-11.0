using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class BlueprintView : MonoBehaviour
{
    private CanvasGroup canvasGroup;

    private void Awake() => canvasGroup = GetComponent<CanvasGroup>();
    private void OnEnable() => GameManager.StateChanged += Apply;
    private void OnDisable() => GameManager.StateChanged -= Apply;
    private void Start() => Apply(GameManager.Instance.State);

    private void Apply(GameState state)
    {
        bool open = state == GameState.Blueprint;
        canvasGroup.alpha = open ? 1f : 0f;
        canvasGroup.interactable = open;
        canvasGroup.blocksRaycasts = open;

        if (open) CableRenderer.RedrawAll();
    }
}