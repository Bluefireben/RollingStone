using System;
using FMODUnity;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AudioSlider : MonoBehaviour
{
    public enum Bus
    {
        Master,
        Music,
        Sfx
    }
    
    [SerializeField] private TextMeshProUGUI handleText;
    [SerializeField] private Bus soundType;

    private void Awake()
    {
        RuntimeManager.StudioSystem.getBankList(out var loadedBanks);
        loadedBanks[0].getBusList(out var myBuses);//754

        float initVol;
        
        switch (soundType)
        {
                case Bus.Master : myBuses[7].getVolume(out initVol, out var idc);
                    break;
                case Bus.Music : myBuses[5].getVolume(out initVol, out idc);
                    break;
                case Bus.Sfx : myBuses[4].getVolume(out initVol, out idc);
                    break;
                default: throw new ArgumentOutOfRangeException("Invalid enum value");
        }

        gameObject.GetComponent<Slider>().value = initVol;
        SetSliderValue(initVol);
    }
    
    public void SetSliderValue(float newVal)
    {
        handleText.text = "" + (int)(newVal*100);
    }
}