using UnityEngine;

public class ExitChuteWorld : MonoBehaviour
{
    [SerializeField] private SinkNode sinkNode;

    private void OnTriggerEnter2D(Collider2D c)
    {
        if (!c.CompareTag("Player")) return;

        if (sinkNode.Value)
        {
            Debug.Log("Level Complete!");
            GameManager.Instance.CompleteLevel();
        }
        else Debug.Log("Chute tertutup");
    }
}