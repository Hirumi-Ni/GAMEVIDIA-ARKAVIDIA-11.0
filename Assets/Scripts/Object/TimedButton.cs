using DG.Tweening;
using UnityEngine;

public class TimedButton : MonoBehaviour, IInteractable
{
    [SerializeField] SourceNode ui;
    [SerializeField] float duration = 3f;

    Tween timer;

    // Sisa waktu untuk ditampilkan di UI (detik)
    public float Remaining => timer != null && timer.IsActive() ? duration * (1f - timer.ElapsedPercentage()) : 0f;

    public void Interact()
    {
        timer?.Kill();          // tekan lagi = mulai ulang dari awal
        ui.SetSignal(true);
        timer = DOVirtual.DelayedCall(duration, () => ui.SetSignal(false)).SetLink(gameObject);
    }
}