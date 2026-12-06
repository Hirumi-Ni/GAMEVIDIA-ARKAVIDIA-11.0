using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class Button : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    [Header("Juice Target & Intensity")]
    [SerializeField] private Transform juiceTarget;
    [SerializeField, Min(0f)] private float juiceIntensity = 1f;

    [Header("Hover Tween")]
    [SerializeField] private float hoverScaleMultiplier = 1.08f;
    [SerializeField] private float hoverTiltAngle = -4f;
    [SerializeField] private float hoverDuration = 0.14f;
    [SerializeField] private Ease hoverEase = Ease.OutBack;
    [SerializeField] private Ease exitEase = Ease.OutQuad;

    [Header("Click Juice (Single Snap)")]
    [SerializeField] private float clickScaleDelta = 0.14f;
    [SerializeField] private float clickTiltDelta = 6f;
    [SerializeField] private float clickDownDuration = 0.07f;
    [SerializeField] private float clickReturnDuration = 0.12f;

    private Vector3 baseScale = Vector3.one;
    private Vector3 baseEuler;
    private bool isHovered;

    private Tween hoverScaleTween;
    private Tween hoverRotateTween;
    private Sequence clickSequence;

    private Transform Target => juiceTarget != null ? juiceTarget : transform;

    private void Awake()
    {
        Transform t = Target;
        baseScale = t.localScale;
        baseEuler = t.localEulerAngles;
    }

    private void OnDisable()
    {
        KillAllTweens();
        isHovered = false;
        ResetTargetImmediate();
    }

    private void OnDestroy()
    {
        KillAllTweens();
    }

    public void ChangeSceneButton(int sceneIndex)
    {
        PlayClickJuice();
        GameScene scene = (GameScene)sceneIndex;
        GameSceneManager.Instance.ChangeScene(scene);

        AudioManager.Instance.PlayAudio(AudioManager.Instance.BUTTON_PRESSED);
    }

    public void RestartButton()
    {
        PlayClickJuice();
        GameSceneManager.Instance.RestartScene();

        AudioManager.Instance.PlayAudio(AudioManager.Instance.BUTTON_PRESSED);
    }

    public void ExitGame()
    {
        PlayClickJuice();

        PlayerPrefs.DeleteKey("HasPlayed");
        PlayerPrefs.Save();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
        AudioManager.Instance.PlayAudio(AudioManager.Instance.BUTTON_HOVER);

        hoverScaleTween?.Kill();
        hoverRotateTween?.Kill();

        Vector3 targetScale = baseScale * hoverScaleMultiplier;
        Vector3 targetEuler = new Vector3(baseEuler.x, baseEuler.y, baseEuler.z + hoverTiltAngle);

        hoverScaleTween = Target.DOScale(targetScale, hoverDuration)
            .SetEase(hoverEase)
            .SetUpdate(true)
            .SetLink(Target.gameObject);

        hoverRotateTween = Target.DOLocalRotate(targetEuler, hoverDuration)
            .SetEase(hoverEase)
            .SetUpdate(true)
            .SetLink(Target.gameObject);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        PlayReturnToNormal();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        PlayClickJuice();
    }

    public void StartGame()
    {
        PlayClickJuice();

        if (PlayerPrefs.GetInt("HasPlayed", 0) == 0)
        {
            PlayerPrefs.SetInt("HasPlayed", 1);
            PlayerPrefs.Save();

            GameSceneManager.Instance.ChangeScene((GameScene)12);
        }
        else
        {
            GameSceneManager.Instance.ChangeScene((GameScene)1);
        }

        AudioManager.Instance.PlayAudio(AudioManager.Instance.BUTTON_PRESSED);
    }

    public void PlayClickJuice()
    {
        if (juiceIntensity <= 0f) return;

        Transform t = Target;
        clickSequence?.Kill();
        hoverScaleTween?.Kill();
        hoverRotateTween?.Kill();

        Vector3 restScale = isHovered ? baseScale * hoverScaleMultiplier : baseScale;
        Vector3 restEuler = isHovered
            ? new Vector3(baseEuler.x, baseEuler.y, baseEuler.z + hoverTiltAngle)
            : baseEuler;

        float deltaS = clickScaleDelta * juiceIntensity;
        float pressedScaleX = restScale.x * (1f + deltaS);
        float pressedScaleY = restScale.y * Mathf.Max(0.2f, 1f - deltaS * 0.85f);
        Vector3 pressedScale = new Vector3(pressedScaleX, pressedScaleY, restScale.z);

        float dirSign = isHovered ? -1f : 1f;
        Vector3 pressedEuler = new Vector3(
            restEuler.x,
            restEuler.y,
            restEuler.z + clickTiltDelta * juiceIntensity * dirSign
        );

        clickSequence = DOTween.Sequence()
            .SetUpdate(true)
            .SetLink(t.gameObject);

        clickSequence.Append(t.DOScale(pressedScale, clickDownDuration).SetEase(Ease.OutQuad));
        clickSequence.Join(t.DOLocalRotate(pressedEuler, clickDownDuration).SetEase(Ease.OutQuad));
        clickSequence.Append(t.DOScale(restScale, clickReturnDuration).SetEase(Ease.OutQuad));
        clickSequence.Join(t.DOLocalRotate(restEuler, clickReturnDuration).SetEase(Ease.OutQuad));
    }

    private void PlayReturnToNormal()
    {
        hoverScaleTween?.Kill();
        hoverRotateTween?.Kill();

        hoverScaleTween = Target.DOScale(baseScale, hoverDuration)
            .SetEase(exitEase)
            .SetUpdate(true)
            .SetLink(Target.gameObject);

        hoverRotateTween = Target.DOLocalRotate(baseEuler, hoverDuration)
            .SetEase(exitEase)
            .SetUpdate(true)
            .SetLink(Target.gameObject);
    }

    private void ResetTargetImmediate()
    {
        if (Target == null) return;
        Target.localScale = baseScale;
        Target.localEulerAngles = baseEuler;
    }

    private void KillAllTweens()
    {
        hoverScaleTween?.Kill();
        hoverRotateTween?.Kill();
        clickSequence?.Kill();
    }
}