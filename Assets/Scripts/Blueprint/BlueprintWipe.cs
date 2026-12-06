using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class BlueprintWipe : MonoBehaviour
{
    [SerializeField] private RectMask2D mask;
    [SerializeField] private Image background;
    [SerializeField] private float duration = 0.4f;

    private CanvasGroup group;
    private Material mat;
    private float progress;
    private Tween tween;

    private void Awake()
    {
        group = GetComponent<CanvasGroup>();
        mat = new Material(background.material);
        background.material = mat;
        Set(0f);
    }

    private void OnEnable() => GameManager.StateChanged += OnState;
    private void OnDisable() => GameManager.StateChanged -= OnState;

    private void Start() => OnState(GameManager.Instance.State);

    private void OnState(GameState state)
    {
        if (state == GameState.Blueprint)
        {
            group.interactable = true;
            group.blocksRaycasts = true;
            Play(1.05f, Ease.OutQuad);            // buka: cepat di awal, melambat
            CableRenderer.RedrawAll();
            AudioManager.Instance.PlayAudio(AudioManager.Instance.BLUEPRINT_MODE_TOGGLE);
        }
        else if (state == GameState.Normal)
        {
            group.interactable = false;
            group.blocksRaycasts = false;
            Play(0f, Ease.InQuad);             // tutup: kebalikan waktu dari buka
            AudioManager.Instance.PlayAudio(AudioManager.Instance.BLUEPRINT_MODE_TOGGLE);
        }
    }

    private void Play(float target, Ease ease)
    {
        tween?.Kill();
        tween = DOTween.To(() => progress, Set, target, duration)
                       .SetEase(ease)
                       .SetUpdate(true)
                       .SetLink(gameObject);
    }

    private void Set(float p)
    {
        progress = p;
        mat.SetFloat("_Progress", p);

        var pad = mask.padding;
        pad.w = mask.rectTransform.rect.height * (1f - p);  // sisi atas tertutup
        mask.padding = pad;
    }
}   