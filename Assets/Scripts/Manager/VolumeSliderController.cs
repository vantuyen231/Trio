using UnityEngine;
using UnityEngine.UI;

public class VolumeSliderController : MonoBehaviour
{
    public Slider volumeSlider;
    private bool isInitializing = true;

    private const string VolumeKey = "MusicVolume";
    private void Start()
    {
        float savedVolume = PlayerPrefs.GetFloat(VolumeKey, 0.265f);

        if (Music.Instance != null)
        {
            isInitializing = true;

            Music.Instance.SetVolume(savedVolume);
            volumeSlider.value = savedVolume;

            isInitializing = false;

            volumeSlider.onValueChanged.AddListener(SetVolume);
        }
    }

    public void SetVolume(float value)
    {
        if (isInitializing) return; 
        if (Music.Instance != null)
        {
            Music.Instance.SetVolume(value);
            PlayerPrefs.SetFloat(VolumeKey, value); 
            PlayerPrefs.Save();
        }
    }
}
