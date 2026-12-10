using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeControl : MonoBehaviour
{
    public AudioMixer audioMixer;
    public Slider volumeSlider;
    
    void Start()
    {
        audioMixer.SetFloat("Volume", PlayerPrefs.GetFloat("Volume"));
        volumeSlider.value = PlayerPrefs.GetFloat("Volume");
    }
    
    public void SetVolume(float volume)
    {
        float dbVolume = volume <= 0 ? -80 : Mathf.Log10(volume) * 20;
        audioMixer.SetFloat("Volume", dbVolume);
        PlayerPrefs.SetFloat("Volume", dbVolume);
    }
}
