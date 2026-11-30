using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    [SerializeField] private SourceNode sourceNode;
    private int occupants;

    void OnTriggerEnter2D(Collider2D c)
    {
        if (!IsOccupant(c)) return;
        Debug.Log($"Plate Occupied by {c}");
        occupants++;
        sourceNode.SetSignal(occupants > 0);
    }

    void OnTriggerExit2D(Collider2D c)
    {
        if (!IsOccupant(c)) return;
        Debug.Log($"{c} left the Plate");
        occupants--;
        sourceNode.SetSignal(occupants > 0);
    }

    private bool IsOccupant(Collider2D c) => c.CompareTag("Player") || c.CompareTag("Box");
}