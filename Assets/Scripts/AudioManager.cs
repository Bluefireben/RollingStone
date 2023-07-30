using System;
using System.Collections;
using FMOD.Studio;
using FMODUnity;
using TarodevController;
using UniRx;
using UnityEngine;
using Random = UnityEngine.Random;
using STOP_MODE = FMOD.Studio.STOP_MODE;

public class AudioManager : MonoBehaviour
{
    public enum SoundType
    {
        Jump,
        Land,
        Death,
        Lose,
        Win,
        UniverseSwitch
    }

    public static AudioManager audioManager;
    
    [SerializeField] private EventReference jumpSound;
    [SerializeField] private EventReference landSound;
    [SerializeField] private EventReference deathSound;
    [SerializeField] private EventReference loseSound;
    [SerializeField] private EventReference winSound;
    [SerializeField] private EventReference backgroundMusic;
    [SerializeField] private EventReference buttonPress;
    [SerializeField] private EventReference universeSwitch;
    [Header("Rolling")]
    [SerializeField] private EventReference rolling;
    [SerializeField] private EventReference[] rollingTypeSounds;
    [Header("Sound Cues")]
    [SerializeField] private EventReference[] waterSoundCues;
    [SerializeField] private EventReference[] cloudSoundCues;
    [SerializeField] private EventReference[] fireSoundCues;
    

    private EventInstance _backgroundMusic;
    private EventInstance _rolling;
    private EventInstance[] _modifiedRollingSounds;
    private EventInstance _currentRollingExtraSound;

    private bool _lowPassFilter;

    private Bus _master;
    private Bus _music;
    private Bus _sfx;

    private readonly ReactiveProperty<float> _masterVol = new();
    private readonly ReactiveProperty<float> _musicVol = new();
    private readonly ReactiveProperty<float> _sfxVol = new();

    private void Awake()
    {
        if (audioManager != null)
        {
            throw new Exception("Cannot have more than one instance of audioSettings");
        }

        audioManager = this;

        RuntimeManager.StudioSystem.getBankList(out var loadedBanks);
        loadedBanks[0].getBusList(out var myBuses);
        _master = myBuses[7];
        _music = myBuses[5];
        _sfx = myBuses[4];
        _master.getVolume(out var curVol, out _);
        _masterVol.Value = curVol;
        _music.getVolume(out curVol, out _);
        _musicVol.Value = curVol;
        _sfx.getVolume(out curVol, out _);
        _sfxVol.Value = curVol;

        _backgroundMusic = RuntimeManager.CreateInstance(backgroundMusic);
        _backgroundMusic.start();
        _rolling = RuntimeManager.CreateInstance(rolling);
        _modifiedRollingSounds = new EventInstance[3];
        for (var x = 0; x < 3; x++)
        {
            _modifiedRollingSounds[x] = RuntimeManager.CreateInstance(rollingTypeSounds[x]);
        }
    }

    private void Start()
    {
        _masterVol.Subscribe(Observer.Create<float>(newVal => _master.setVolume(newVal)));
        _musicVol.Subscribe(Observer.Create<float>(newVal => _music.setVolume(newVal)));
        _sfxVol.Subscribe(Observer.Create<float>(newVal => _sfx.setVolume(newVal)));
    }

    public void StartLevel()
    {
        _backgroundMusic.setParameterByName("Universes Music", 0);
        _backgroundMusic.setParameterByName("Level Start", 1);
    }

    public void SetMasterVolume(float newVal)
    {
        _masterVol.Value = newVal;
    }

    public void SetMusicVolume(float newVal)
    {
        _musicVol.Value = newVal;
    }

    public void SetSfxVolume(float newVal)
    {
        _sfxVol.Value = newVal;
    }

    /// <param name="soundType"> <br/>
    /// "Jump" <br/>
    /// "Land" <br/>
    /// "Death" <br/>
    /// "Lose" <br/>
    /// "Win" <br/>
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public void PlaySound(SoundType soundType)
    {
        if (soundType is SoundType.Death or SoundType.Win)
        {
            StartCoroutine(PlaySequencedUniverseSwitch());
        }

        RuntimeManager.PlayOneShot(soundType switch
        {
            SoundType.Jump => jumpSound,
            SoundType.Land => landSound,
            SoundType.Death =>deathSound,
            SoundType.Lose => loseSound,
            SoundType.Win => winSound,
            SoundType.UniverseSwitch => universeSwitch,
            _ => throw new ArgumentOutOfRangeException()
        });
    }

    private IEnumerator PlaySequencedUniverseSwitch()
    {
        yield return new WaitForSeconds(0.25f);
        RuntimeManager.PlayOneShot(universeSwitch);
    }

    public void PlaySoundCue(Universe universe)
    {
        if (UniverseManager.GetCurUniverse() == universe)
        {
            return;
        }

        var ranNum = Random.Range(0, 3);
        RuntimeManager.PlayOneShot(universe switch
        {
            Universe.Clouds => cloudSoundCues[ranNum],
            Universe.Water => waterSoundCues[ranNum],
            Universe.Fire => fireSoundCues[ranNum],
            _ => throw new ArgumentOutOfRangeException("Invalid enum given: " + universe)
        });
    }


    public void SetBackgroundMusic(Universe universe)
    {
        RuntimeManager.StudioSystem.setParameterByName("Low Pass", universe == Universe.Water ? 1 : 0);
        _backgroundMusic.setParameterByName("Universes Music", (int) universe);
    }

    public void ResetMusic()
    {
        StopRolling();
        _backgroundMusic.setParameterByName("Level Start", 0);
    }

    public void StartRolling(PlayerController.PlatformType platformType)
    {
        _rolling.start();
        _currentRollingExtraSound.stop(STOP_MODE.IMMEDIATE);
        if (platformType == PlayerController.PlatformType.Stone) return;
        _currentRollingExtraSound = _modifiedRollingSounds[(int) platformType];
        _currentRollingExtraSound.start();
    }

    public void StopRolling()
    {
        _rolling.stop(STOP_MODE.IMMEDIATE);
        _currentRollingExtraSound.stop(STOP_MODE.IMMEDIATE);
    }

    public void PressButtonSound()
    {
        RuntimeManager.PlayOneShot(buttonPress);
    }
}