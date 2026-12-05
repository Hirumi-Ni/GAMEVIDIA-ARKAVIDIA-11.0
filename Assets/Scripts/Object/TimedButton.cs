using TMPro;
using UnityEngine;

public class MoveTimedButtonWorld : MonoBehaviour, IInteractable
{
    [Header("Circuit Reference")]
    [SerializeField] MoveTimedButtonSource sourceNode;

    [Header("World UI & Visual")]
    [SerializeField] TMP_Text movesText;
    [SerializeField] SpriteRenderer buttonSpriteRenderer;
    [SerializeField] Sprite activeSprite;
    [SerializeField] Sprite inactiveSprite;

    void OnEnable()
    {
        if (sourceNode != null)
        {
            sourceNode.OnButtonUpdated += HandleButtonUpdated;
            HandleButtonUpdated(sourceNode);
        }
        else
        {
            RefreshText(0);
        }
    }

    void OnDisable()
    {
        if (sourceNode != null) sourceNode.OnButtonUpdated -= HandleButtonUpdated;
    }

    public void Interact()
    {
        Press();
    }

    private void Press()
    {
        if (sourceNode != null) sourceNode.PressButton();
    }

    void HandleButtonUpdated(MoveTimedButtonSource source)
    {
        if (source == null) return;

        RefreshText(source.RemainingMoves);

        if (buttonSpriteRenderer != null)
        {
            if (source.Signal && activeSprite != null) buttonSpriteRenderer.sprite = activeSprite;
            else if (!source.Signal && inactiveSprite != null) buttonSpriteRenderer.sprite = inactiveSprite;
        }
    }

    void RefreshText(int moves)
    {
        if (movesText == null) return;
        movesText.text = moves > 0 ? $"{moves}" : "0";
    }
}