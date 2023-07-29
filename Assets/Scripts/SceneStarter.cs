using UnityEngine;

public class SceneStarter : MonoBehaviour
{
    //Don't judge
    private void Awake()
    {
        AudioManager.audioManager.StartLevel();
        Cursor.visible = false;
    }
}