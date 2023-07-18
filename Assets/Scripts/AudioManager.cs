using System;
using System.Collections;
using FMOD.Studio;
using FMODUnity;
using UniRx;
using UnityEngine;
using STOP_MODE = FMOD.Studio.STOP_MODE;

public class AudioManager : MonoBehaviour
{
    public enum SoundType
    {
        Jump,
        Land,
        Death,
        Lose,
        Win
    }

    public static AudioManager audioManager;

    [SerializeField] private EventReference jumpSound;
    [SerializeField] private EventReference landSound;
    [SerializeField] private EventReference deathSound;
    [SerializeField] private EventReference loseSound;
    [SerializeField] private EventReference winSound;
    [SerializeField] private EventReference backgroundMusic;
    [SerializeField] private EventReference rolling;
    [SerializeField] private EventReference buttonPress;

    private EventInstance _backgroundMusic;
    private EventInstance _rolling;

    private bool _lowPassFilter;

    private Bus _master;
    private Bus _music;
    private Bus _sfx;

    private readonly ReactiveProperty<float> _masterVol = new(1f);
    private readonly ReactiveProperty<float> _musicVol = new(0.5f);
    private readonly ReactiveProperty<float> _sfxVol = new(0.5f);

    private void Awake()
    {
        if (audioManager != null)
        {
            throw new Exception("Cannot have more than one instance of audioSettings");
        }

        audioManager = this;
        
        _backgroundMusic = RuntimeManager.CreateInstance(backgroundMusic);
        _backgroundMusic.start();
        _backgroundMusic.setParameterByName("Universes Music", 0);
        _backgroundMusic.setParameterByName("Level Start", 1);
        _rolling = RuntimeManager.CreateInstance(rolling);
        
        
        _master = RuntimeManager.GetBus("bus:/Master");
        _music = RuntimeManager.GetBus("bus:/Master/Music Bus");
        _sfx = RuntimeManager.GetBus("bus:/Master/SFX Bus");
    }

    private void Start()
    {
        _masterVol.Subscribe(Observer.Create<float>(newVal =>
        {
            Debug.Log("New mastervolume: " + newVal);
            _master.setVolume(newVal);
        }));
        _musicVol.Subscribe(Observer.Create<float>(newVal => _music.setVolume(newVal)));
        _sfxVol.Subscribe(Observer.Create<float>(newVal => _sfx.setVolume(newVal)));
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
        RuntimeManager.PlayOneShot(soundType switch
        {
            SoundType.Jump => jumpSound,
            SoundType.Land => landSound,
            SoundType.Death => deathSound,
            SoundType.Lose => loseSound,
            SoundType.Win => winSound,
            _ => throw new ArgumentOutOfRangeException()
        });
    }

    public void PlaySoundCue(Universe universe)
    {
        if (UniverseManager.GetCurUniverse() == universe)
        {
            Debug.Log("SoundCue suppressed");
            return;
        }
        var param = universe switch
        {
            Universe.Clouds => "Cloud Cue",
            Universe.Water => "Water Cue",
            Universe.Fire => "Fire Cue",
            _ => throw new ArgumentOutOfRangeException("Invalid enum given: " + universe)
        };
        _backgroundMusic.setParameterByName(param, 1);
        Debug.Log("SoundCue started: " + param);
        StartCoroutine(StopCue(param));
    }

    private IEnumerator StopCue(string param)
    {
        yield return new WaitForSeconds(1);
        _backgroundMusic.setParameterByName(param, 0);
    }

    public void SetBackgroundMusic(Universe universe)
    {
        RuntimeManager.StudioSystem.setParameterByName("Low Pass", universe == Universe.Water ? 1 : 0);
        _backgroundMusic.setParameterByName("Universes Music", (int) universe);
    }

    public void ResetMusic()
    {
        _backgroundMusic.setParameterByName("Level Start", 0);
    }
    
    public void StartRolling()
    {
        _rolling.start();
    }

    public void StopRolling()
    {
        _rolling.stop(STOP_MODE.ALLOWFADEOUT);
    }

    public void PressButtonSound()
    {
        RuntimeManager.PlayOneShot(buttonPress);
    }
}