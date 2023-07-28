using UniRx;
using UnityEngine;

public class StateMachine : MonoBehaviour
{
    public ReactiveProperty<Universe> curUniverse = new (Universe.Clouds);
    
    public void SetUniverse(int universe)
    {
        curUniverse.Value = (Universe) universe;
        SetSoundtrack((Universe) universe);
        AudioManager.audioManager.PlaySound(AudioManager.SoundType.UniverseSwitch);
    }

    private void SetSoundtrack(Universe universe)
    {
        AudioManager.audioManager.SetBackgroundMusic(universe);
    }

    public Universe GetUniverse()
    {
        return curUniverse.Value;
    }
}