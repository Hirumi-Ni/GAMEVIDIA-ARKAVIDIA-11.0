using System;
using UnityEngine;

public class MoveTimedButtonSource : SourceNode
{
    public static event Action OnPlayerMoved;

    [Header("Move Timer Settings")]
    [SerializeField] private int maxMoves = 4;

    private int remainingMoves;

    public int RemainingMoves => remainingMoves;
    public int MaxMoves => maxMoves;

    public event Action<MoveTimedButtonSource> OnButtonUpdated;

    protected override void Start()
    {
        if (StartActive)
        {
            remainingMoves = Mathf.Max(0, maxMoves);
            SetSignal(remainingMoves > 0);
        }
        else
        {
            remainingMoves = 0;
            base.Start();
        }

        OnButtonUpdated?.Invoke(this);
    }

    void OnEnable()
    {
        OnPlayerMoved += HandlePlayerMoved;
        OnButtonUpdated?.Invoke(this);
    }

    void OnDisable()
    {
        OnPlayerMoved -= HandlePlayerMoved;
    }

    public void PressButton()
    {
        remainingMoves = Mathf.Max(0, maxMoves);
        SetSignal(remainingMoves > 0);
        OnButtonUpdated?.Invoke(this);
    }

    void HandlePlayerMoved()
    {
        if (!Signal || remainingMoves <= 0) return;

        remainingMoves--;
        if (remainingMoves <= 0)
        {
            remainingMoves = 0;
            SetSignal(false);
        }

        OnButtonUpdated?.Invoke(this);
    }

    public static void NotifyPlayerMoved()
    {
        OnPlayerMoved?.Invoke();
    }
}