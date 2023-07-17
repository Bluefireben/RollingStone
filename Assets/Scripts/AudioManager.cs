using System;
using FMOD.Studio;
using FMODUnity;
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
        Win
    }

    public static AudioManager audioManager;

    [SerializeField] private EventReference[] cloudSounds;
    [SerializeField] private EventReference[] waterSounds;
    [SerializeField] private EventReference[] fireSounds;
    [SerializeField] private EventReference jumpSound;
    [SerializeField] private EventReference landSound;
    [SerializeField] private EventReference deathSound;
    [SerializeField] private EventReference loseSound;
    [SerializeField] private EventReference winSound;

    [SerializeField] private EventReference[] backgroundMusic; //cloud, water, fire
    private EventInstance _curBackgroundMusic;
    
    
    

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

        _master = RuntimeManager.GetBus("bus:/Master");
        _music = RuntimeManager.GetBus("bus:/Master/Music");
        _sfx = RuntimeManager.GetBus("bus:/Master/SFX");
    }

    private void Start()
    {
        _masterVol.Subscribe(Observer.Create<float>(newVal => _master.setVolume(newVal)));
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

    public void PlaySoundCue(Universe universe)
    {
        var options = universe switch
        {
            Universe.Clouds => cloudSounds,
            Universe.Water => waterSounds,
            Universe.Fire => fireSounds,
            _ => throw new ArgumentOutOfRangeException()
        };
        RuntimeManager.PlayOneShot(options[Random.Range(0, 3)]);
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

    public void SetMusic(Universe universe)
    {
        _curBackgroundMusic.stop(STOP_MODE.ALLOWFADEOUT);
        _curBackgroundMusic = RuntimeManager.CreateInstance(backgroundMusic[(int) universe]);
        _curBackgroundMusic.start();
    }
}