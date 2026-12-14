using UnityEngine;

public class MainTheme : MonoBehaviour
{
    [SerializeField] private SettingsMenu settings;

    private float _baseVolume;
    private float _currentMainVolume =1;

    private void Start()
    {
        _baseVolume = GetComponent<AudioSource>().volume;
    }
    private void Update()
    {
        if (_currentMainVolume == settings.CurrentVolume) return;


        _currentMainVolume = settings.CurrentVolume;
        GetComponent<AudioSource>().volume = _baseVolume * _currentMainVolume;
    }
}
