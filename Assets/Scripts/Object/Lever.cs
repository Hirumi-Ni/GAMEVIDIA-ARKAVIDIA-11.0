using UnityEngine;

public class Lever : MonoBehaviour, IInteractable
{
    [SerializeField] SourceNode ui;
    public void Interact() => ui.SetSignal(!ui.Signal);
}