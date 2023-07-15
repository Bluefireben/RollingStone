using TMPro;
using UnityEngine;

public class AudioSlider : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI handleText;
    
    public void SetSliderValue(float newVal)
    {
        handleText.text = "" + (int)(newVal*100);
    }
}