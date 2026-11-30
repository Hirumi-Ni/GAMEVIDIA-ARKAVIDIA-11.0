using UnityEngine;

public class SinkBlocker : MonoBehaviour
{
    [SerializeField] SinkNode ui;
    [SerializeField] Collider2D blocker;

    void OnEnable() => ui.Changed += Apply;
    void OnDisable() => ui.Changed -= Apply;

    void Apply(bool open) => blocker.enabled = !open;
}