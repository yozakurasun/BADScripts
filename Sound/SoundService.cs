using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Audio;

public class SoundService : SingletonMonoBehaviour<SoundService>
{
    [SerializeField] private SEClips _seClips;
    [SerializeField] private BGMClips _bgmClips;

    [SerializeField] private AudioSource _bgmAudioSourceA;
    [SerializeField] private AudioSource _bgmAudioSourceB;
    [SerializeField] private AudioSource _seAudioSource;

    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private AudioMixerSnapshot _snapshotA;
    [SerializeField] private AudioMixerSnapshot _snapshotB;

    private BGMType _currentBGMType = BGMType.None;
    private bool _isActiveSourceA = false;

    protected override void Awake()
    {
        base.Awake();  
        DontDestroyOnLoad(this);
    }

    public float SetVolumeSliderValue(AudioType audioType)
    {
        switch (audioType)
        {
            case AudioType.MasterVolume:
                _audioMixer.GetFloat("Master", out float masterVolume);
                return masterVolume;
            case AudioType.BGMVolume:
                _audioMixer.GetFloat("BGM", out float bgmVolume);
                return bgmVolume;
            case AudioType.SEVolume:
                _audioMixer.GetFloat("SE", out float seVolume);
                return seVolume;
            default:
                Debug.LogWarning($"Invalid audio type: {audioType}");
                return 0f;
        }
    }

    public void PlaySE(SEType type)
    {
        SEClip clip = _seClips.GetSEClip(type);
        if (clip == null) return;

        _seAudioSource.PlayOneShot(clip.Clip);
    }

    public async UniTask PlayBGM(BGMType type, float fadeTime = 1f)
    {
        if(type == _currentBGMType) return;

        BGMClip clip = _bgmClips.GetBGMClip(type);
        if (clip == null) return;

        _currentBGMType = type;
        AudioSource nextSource = _isActiveSourceA ? _bgmAudioSourceB : _bgmAudioSourceA;
        AudioMixerSnapshot targetSnapshot = _isActiveSourceA ? _snapshotB : _snapshotA;

        // 次のBGMセット
        nextSource.clip = clip.Clip;
        nextSource.Play();
        
        // クロスフェード
        targetSnapshot.TransitionTo(fadeTime);

        // フェード待機
        await UniTask.Delay(System.TimeSpan.FromSeconds(fadeTime));

        // 前のAudioSource停止
        if (_isActiveSourceA) _bgmAudioSourceA.Stop();
        else _bgmAudioSourceB.Stop();
            
        _isActiveSourceA = !_isActiveSourceA;
    }

    public void SetVolume(AudioType audioType, float volume)
    {
        switch (audioType)
        {
            case AudioType.MasterVolume:
                _audioMixer.SetFloat("Master", volume);
                break;
            case AudioType.BGMVolume:
                _audioMixer.SetFloat("BGM", volume);
                break;
            case AudioType.SEVolume:
                _audioMixer.SetFloat("SE", volume);
                break;
            default:
                Debug.LogWarning($"Invalid audio type: {audioType}");
                break;
        }
    }
}

public enum AudioType
{
    None = 0,
    MasterVolume = 1,
    BGMVolume = 2,
    SEVolume = 3,
    Max = 4
}
