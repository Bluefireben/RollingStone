using UnityEngine;

public class SoundCueTrigger : MonoBehaviour
{
    [SerializeField] private Universe nextUniverse;
    
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger Entered");
        if (other.CompareTag("Player"))
        {
            AudioManager.audioManager.PlaySoundCue(nextUniverse);
        }
    }
}