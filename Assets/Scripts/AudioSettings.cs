using System;
using FMOD.Studio;
using FMODUnity;
using UniRx;
using UnityEngine;

public class AudioSettings : MonoBehaviour
{
    private Bus _master;
    private Bus _music;
    private Bus _sfx;

    private readonly ReactiveProperty<float> _masterVol = new(1f);
    private readonly ReactiveProperty<float> _musicVol = new(0.5f);
    private readonly ReactiveProperty<float> _sfxVol = new(0.5f);

    private void Awake()
    {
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
}