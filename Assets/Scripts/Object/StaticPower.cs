using UnityEngine;

public class StaticPower : MonoBehaviour
{
    [SerializeField] SourceNode ui;
    void Start() => ui.SetSignal(true);
}