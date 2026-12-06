
using UnityEngine;
using Ami.BroAudio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    #region [Sounds]

    [Header("BGM")]
    public SoundID LEVEL;
    public SoundID MAIN_MENU;

    [Header("SFX_BLUEPRINT")]
    public SoundID BLUEPRINT_MODE_TOGGLE;
    public SoundID CABLE_CONNECTED;
    public SoundID CABLE_DISCONNECTED;
    public SoundID NODE_DRAGGED;

    [Header("SFX_INGAME")]
    public SoundID BOX_PUSHED;
    public SoundID BRIDGE_ACTIVATED;
    public SoundID BRIDGE_DEACTIVATED;
    public SoundID LEVEL_FINISHED;
    public SoundID PRESSURE_PLATE_DOWN;
    public SoundID PRESSURE_PLATE_UP;
    public SoundID STEP;
    public SoundID SWITCH_DOWN;
    public SoundID SWITCH_UP;
    public SoundID TIMED_BUTTON_FINISHED;
    public SoundID TIMED_BUTTON_PRESSED;
    public SoundID TRAPDOOR_CLOSING;
    public SoundID TRAPDOOR_OPENING;

    [Header("SFX_UI")]
    public SoundID BUTTON_HOVER;
    public SoundID BUTTON_PRESSED;

    #endregion

    private SoundID currentBGM;
    private bool hasCurrentBGM = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start() => UpdateBGM();
    public void PlayAudio(SoundID sound) => BroAudio.Play(sound);
    public void StopAudio(SoundID sound)
    {
        BroAudio.Stop(sound);

        if (hasCurrentBGM && currentBGM.Equals(sound))
        {
            hasCurrentBGM = false;
        }
    }

    public void UpdateBGM()
    {
        if (GameSceneManager.Instance == null) return;

        int sceneIndex = GameSceneManager.Instance.CurrentSceneIndex;

        SoundID targetBGM = (sceneIndex == 0 || sceneIndex == 1) ? MAIN_MENU : LEVEL;

        if (hasCurrentBGM && currentBGM.Equals(targetBGM)) return;

        if (hasCurrentBGM)
        {
            BroAudio.Stop(currentBGM);
        }

        currentBGM = targetBGM;
        hasCurrentBGM = true;

        BroAudio.Play(currentBGM);
    }
}
