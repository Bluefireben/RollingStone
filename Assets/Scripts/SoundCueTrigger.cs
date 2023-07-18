using UnityEngine;

public class SoundCueTrigger : MonoBehaviour
{
    [SerializeField] private Universe nextUniverse;

    public void PlayCue()
    {
        AudioManager.audioManager.PlaySoundCue(nextUniverse);
    }
}